using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Purupuru.ThreeLayer.Common;
using Purupuru.ThreeLayer.Data;
using Purupuru.ThreeLayer.Data.Customers;

namespace Purupuru.ThreeLayer.Screens
{
    /// <summary>
    /// A screen does three things: build controls, react to events, call a data module.
    /// It never sees SQL, a connection, or a reader.
    /// </summary>
    public sealed class CustomerListForm : Form
    {
        private readonly IContainer components = new Container();
        private readonly ICustomerData _customers;

        private TextBox _searchText;
        private Button _searchButton;
        private DataGridView _grid;
        private Label _status;

        public CustomerListForm(AppSettings settings)
        {
            InitializeComponent();

            // The form owns the module. Dispose(form) => Dispose(module). Same idea as a Delphi TDataModule.
            _customers = DataModules.CreateCustomerData(settings, components);
            Text = "Customers (" + settings.Provider + ")";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Reload();
        }

        private void Reload()
        {
            try
            {
                var table = _customers.Search(_searchText.Text);
                _grid.DataSource = table;
                _status.Text = table.Rows.Count + " customer(s)";
            }
            catch (Exception ex)
            {
                // The screen does not know which database failed or why. It only knows the user must be told.
                _status.Text = "Load failed";
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            _searchText = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(3, 6, 3, 3) };
            _searchButton = new Button { Text = "Search", AutoSize = true, Margin = new Padding(3) };
            _searchButton.Click += (s, e) => Reload();
            AcceptButton = _searchButton;

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false
            };

            _status = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 0, 3, 0) };

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(6) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
            layout.Controls.Add(_searchText, 0, 0);
            layout.Controls.Add(_searchButton, 1, 0);
            layout.Controls.Add(_grid, 0, 1);
            layout.SetColumnSpan(_grid, 2);
            layout.Controls.Add(_status, 0, 2);
            layout.SetColumnSpan(_status, 2);

            Controls.Add(layout);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(720, 420);
            MinimumSize = new Size(480, 300);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
