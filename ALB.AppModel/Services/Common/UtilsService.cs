using ALB.DataModel.Data;

namespace ALB.AppModel.Services.Common
{
    public class UtilsService(AlbDbContext context) : IUtilsService
    {
        private readonly AlbDbContext db = context;
        //private readonly IToastService toastService;

        //IToastService toastService
        //this.toastService = toastService;

        public void UnderConstruction()
        {
            //toastService.ShowWarning(localeMessages["Under construction"]);
        }
    }
}
