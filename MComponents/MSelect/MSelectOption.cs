using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;

namespace MComponents.MSelect
{
    public class MSelectOption : ComponentBase, IDisposable
    {
        [Parameter]
        public object Value { get; set; }

        [Parameter]
        public string Text { get; set; }

        [Parameter]
        public string Group { get; set; }

        [Parameter]
        public string Identifier { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public bool ShowOnlyIfNoSearchResults { get; set; } = false;

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        [CascadingParameter(Name = "MSelectOptGroupLabel")]
        public string CascadedGroupLabel { get; set; }

        public string EffectiveGroup => Group ?? CascadedGroupLabel;

        public string GetSearchText() => Text ?? Value?.ToString() ?? string.Empty;

        private IMSelect mSelect;

        [CascadingParameter]
        public IMSelect MSelect
        {
            get => mSelect;
            set
            {
                if (!ReferenceEquals(value, mSelect))
                {
                    mSelect?.UnregisterOption(this);
                    mSelect = value;
                    mSelect?.RegisterOption(this);
                }
            }
        }

        public void Dispose()
        {
            mSelect?.UnregisterOption(this);
            mSelect = null;
        }
    }
}
