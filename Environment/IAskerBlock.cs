using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace Examath.Core.Environment
{
    /// <summary>
    /// Represents a block in the <see cref="Asker"/> dialog
    /// </summary>
    public interface IAskerBlock
    {
        /// <summary>
        /// Creates a Element associated with this AskerBlock
        /// </summary>
        /// <returns>The created control</returns>
        internal Control GetControl();

        internal void Finish(Control control);
    }

    /// <summary>
    /// Outputs an <see cref="object"/>, as a <see cref="Label"/>, in the <see cref="Asker"/> dialog
    /// </summary>
    public class AskerNote : IAskerBlock
    {
        private object _Content;
        private string _ContentStringFormat;
        private string? _BindingProperty = null;

        /// <summary>
        /// Defines an <see cref="AskerNote"/> with the specified <paramref name="content"/>
        /// </summary>
        /// <param name="content">The content of the displayed <see cref="Label"/></param>
        /// <param name="contentStringFormat">Sets the <see cref="ContentControl.ContentStringFormat"/> of the displayed <see cref="Label"/></param>
        public AskerNote(object content, string contentStringFormat = "")
        {
            _Content = content;
            _ContentStringFormat = contentStringFormat;
        }

        /// <summary>
        /// Defines an <see cref="AskerNote"/> bound to the specified <paramref name="source"/>
        /// </summary>
        /// <param name="source">Source of binding</param>
        /// <param name="property">Property to bind</param>
        /// <param name="contentStringFormat">Sets the <see cref="ContentControl.ContentStringFormat"/> of the displayed <see cref="Label"/></param>
        public AskerNote(object source, string property, string contentStringFormat = "")
        {
            _Content = source;
            _BindingProperty = property;
            _ContentStringFormat = contentStringFormat;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public Control GetControl()
        {
            Label label = new();

            if (_BindingProperty != null)
            {
                Binding binding = new()
                {
                    Source = _Content,
                    Path = new PropertyPath(_BindingProperty),
                    Mode = BindingMode.OneWay,
                };

                BindingOperations.SetBinding(label, ContentControl.ContentProperty, binding);
            }
            else
            {
                label.Content = _Content;
            };

            if (_ContentStringFormat != string.Empty) label.ContentStringFormat = _ContentStringFormat;

            return label;
        }

        /// <summary>
        /// Clears bindings if any
        /// </summary>
        /// <param name="control"></param>
        public void Finish(Control control)
        {
            BindingOperations.ClearAllBindings(control);
        }
    }

    /// <summary>
    /// Groups several blocks inside an <see cref="Expander"/> in the <see cref="Asker"/> dialog
    /// </summary>
    public class AskerGroup : IAskerBlock
    {
        private AskerGroupOptions _AskerGroupOptions;
        private IAskerBlock[] _AskerBlocks;

        /// <summary>
        /// Creates a group of blocks
        /// </summary>
        /// <param name="askerGroupOptions">The header and initial state. Use null for default.</param>
        /// <param name="askerBlocks">The blocks to display in this group</param>
        public AskerGroup(AskerGroupOptions? askerGroupOptions, params IAskerBlock[] askerBlocks)
        {
            _AskerGroupOptions = askerGroupOptions ?? new();
            _AskerBlocks = askerBlocks;
        }

        Control IAskerBlock.GetControl()
        {
            ListBox listBox = new();
            listBox.SetValue(Grid.IsSharedSizeScopeProperty, false);
            PopulateBlocks(listBox, _AskerBlocks);
            Expander expander = new()
            {
                Header = _AskerGroupOptions.Header,
                IsExpanded = _AskerGroupOptions.IsExpanded,
                Content = listBox,
                Margin = new(1),
            };
            return expander;
        }

        void IAskerBlock.Finish(Control control)
        {
            FinishBlocks((ListBox)((Expander)control).Content, _AskerBlocks);
        }

        /// <summary>
        /// Adds the control of each block to a <see cref="ListBox"/>, skipping null blocks
        /// </summary>
        /// <param name="listBox">The list to add to</param>
        /// <param name="_AskerBlocks">The blocks to add</param>
        public static void PopulateBlocks(ListBox listBox, IAskerBlock[] _AskerBlocks)
        {
            foreach (IAskerBlock askerBlock in _AskerBlocks)
            {
                if (askerBlock != null) listBox.Items.Add(askerBlock.GetControl());
            }
        }

        /// <summary>
        /// Finishes each block, which writes back the answers. Does nothing if any block is null.
        /// </summary>
        /// <param name="listbox">The list filled by <see cref="PopulateBlocks"/></param>
        /// <param name="_AskerBlocks">The same blocks that were added</param>
        public static void FinishBlocks(ListBox listbox, IAskerBlock[] _AskerBlocks)
        {
            if (listbox.Items.Count == _AskerBlocks.Length)
            {
                for (int i = 0; i < _AskerBlocks.Length; i++)
                {
                    if (_AskerBlocks[i] != null) _AskerBlocks[i].Finish((Control)listbox.Items[i]);
                }
            }
        }
    }

    /// <summary>
    /// Represents the options of an <see cref="AskerGroup"/>
    /// </summary>
    public class AskerGroupOptions
    {
        /// <summary>
        /// Gets the heading of the group
        /// </summary>
        public string Header { get; private set; }
        /// <summary>
        /// Gets whether the group starts expanded
        /// </summary>
        public bool IsExpanded { get; private set; }

        /// <summary>
        /// Creates a new <see cref="AskerGroupOptions"/> instance
        /// </summary>
        /// <param name="header">The heading of the group</param>
        /// <param name="isExpanded">Whether the group starts expanded</param>
        public AskerGroupOptions(string header = "Group", bool isExpanded = false)
        {
            Header = header;
            IsExpanded = isExpanded;
        }
    }
}
