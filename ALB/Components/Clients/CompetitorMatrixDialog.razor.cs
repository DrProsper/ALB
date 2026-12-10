using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Clients;

public partial class CompetitorMatrixDialog
{
    [Parameter] public Guid ClientId { get; set; }
    private const short AllTabs = 0;
    private readonly string[] Manufacturers = ["SHIMADZU", "WATHERS", "THERMO", "PERKIN", "ABSciex", "OTHERS"];
    private readonly string[] Instruments = ["GC", "GC/MS", "GC/MS/MS", "LC", "LC/MS SQ", "LC/MS QQQ", "LC/MS Q-TOF (TOF)", "Dissolution", "ICP-OES", "ICP-MS", "AAS", "UV-VIS", "FT-IR", "CE"];
    private static readonly short[] NumericColumns = [1, 2, 3];
    private readonly string[] Categories = ["R&D", "QC", DirectoryResources.EquipmentOther];
    private const int ManufacturerAxis = 1, InstrumentAxis = 2, CategoryAxis = 3;
    private Dictionary<int,string[]> Axes => new() { [ManufacturerAxis]=Manufacturers, [InstrumentAxis]=Instruments, [CategoryAxis]=Categories };
    private readonly Dictionary<(int,int), CompetitorMatrixCaption> Changes = [];
    private bool MayConfigure;
    private short Tab = 1;
    private Dictionary<(short Tab, short Row, short Column), ClientCompetitorCell> Cells = [];
    private HashSet<MatrixValue> Original = [];
    protected override async Task LoadAsync()
    {
        Cells = (await Directory.GetCompetitorCellsAsync(ClientId)).ToDictionary(c => (c.Tab, c.Row, c.Column));
        Original = Cells.Values.Select(MatrixValue.From).ToHashSet();
        var principal = await Directory.GetPrincipalAsync();
        MayConfigure = DirectoryRights.IsSuperuser(principal);
        foreach (var caption in await Directory.GetMatrixCaptionsAsync())
            if (Axes.TryGetValue(caption.Axis,out var values) && (uint)caption.Position < values.Length)
                values[caption.Position] = caption.Caption;
    }
    private void ChangeCaption(int axis,int position,string value)
    {
        Axes[axis][position] = value;
        Changes[(axis,position)] = new CompetitorMatrixCaption { Axis=axis,Position=position,Caption=value };
    }
    private Task SaveCaptionsAsync() => RunAsync(async () => { await Directory.SaveMatrixCaptionsAsync(Changes.Values.ToArray()); Changes.Clear(); });
    private ClientCompetitorCell Cell(short tab, short row, short column)
    {
        var key = (tab, row, column);
        if (!Cells.TryGetValue(key, out var item))
            Cells[key] = item = new ClientCompetitorCell { ClientId = ClientId, Tab = tab, Row = row, Column = column };
        return item;
    }
    private int? Total(short tab, short row)
    {
        var sum = Cells.Values.Where(c => c.Tab > 0 && (tab == AllTabs || c.Tab == tab) && c.Row == row && NumericColumns.Contains(c.Column)).Sum(c => c.Quantity ?? 0);
        return sum == 0 ? null : sum;
    }
    private Task SaveAsync() => RunAsync(async () =>
    {
        // ALBASE хранила и итоги. Обновляем их из ввода по всем вкладкам в той же транзакции.
        for (short row = 1; row <= Instruments.Length; row++)
        {
            for (short tab = 1; tab <= Manufacturers.Length; tab++) Cell(tab,row,4).Quantity = Total(tab,row);
            Cell(AllTabs,row,1).Quantity = Total(AllTabs,row);
        }
        await Directory.SaveCompetitorCellsAsync(ClientId, Cells.Values.ToArray(), Original);
        Dialog.Close(DialogResult.Ok(true));
    });
}
