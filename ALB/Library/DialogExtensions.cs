using ALB.Components.MessageBox;

namespace ALB.Library
{
    public static class DialogExtensions
    {
        public static DialogParameters<MessageBoxCustom> SetTitle(this DialogParameters<MessageBoxCustom> parameters, string title)
        {
            if (parameters.TryGet(x => x.Title) is null)
            {
                parameters.Add(x => x.Title, title);
            }
            return parameters;

        }

    }
}
