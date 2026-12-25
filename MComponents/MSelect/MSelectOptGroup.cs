using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace MComponents.MSelect
{
    public class MSelectOptGroup : ComponentBase
    {
        [Parameter]
        public string Label { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder pBuilder)
        {
            pBuilder.OpenComponent<CascadingValue<string>>(0);
            pBuilder.AddAttribute(1, "Name", "MSelectOptGroupLabel");
            pBuilder.AddAttribute(2, "Value", Label);
            pBuilder.AddAttribute(3, "ChildContent", ChildContent);
            pBuilder.CloseComponent();
        }
    }
}
