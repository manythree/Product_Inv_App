namespace ProductInventoryApp.UI
{
    using ProductInventoryApp.Models;

    /// <summary>
    /// Dialog form for adding or editing a product.
    /// Provides validation and data binding for product creation/modification.
    /// </summary>
    public partial class AddEditProductForm : Form
    {
        private readonly bool _isEditMode;
        private readonly Product? _existingProduct;

        public string ProductName { get; private set; } = string.Empty;
        public string ProductDescription { get; private set; } = string.Empty;
        public decimal ProductPrice { get; private set; }
        public int ProductQuantity { get; private set; }

        public AddEditProductForm()
        {
            _isEditMode = false;
            InitializeComponent();
            this.Text = "Add New Product";
        }

        public AddEditProductForm(Product product)
        {
            _isEditMode = true;
            _existingProduct = product;
            InitializeComponent();
            this.Text = "Edit Product";
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Segoe UI", 10);
            this.BackColor = Color.WhiteSmoke;

            // Create main table layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(15),
                BackColor = Color.WhiteSmoke,
                AutoSize = true
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < 5; i++)
            {
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            }
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // buttons row

            // ===== PRODUCT NAME =====
            var nameLabel = new Label
            {
                Text = "Product Name:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainLayout.Controls.Add(nameLabel, 0, 0);

            NameTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 5, 0, 5)
            };
            mainLayout.Controls.Add(NameTextBox, 1, 0);

            // ===== DESCRIPTION =====
            var descriptionLabel = new Label
            {
                Text = "Description:",
                Anchor = AnchorStyles.Left | AnchorStyles.Top,
                AutoSize = true,
                TextAlign = ContentAlignment.TopLeft
            };
            mainLayout.Controls.Add(descriptionLabel, 0, 1);

            DescriptionTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 5, 0, 5),
                Multiline = true,
                AcceptsReturn = true,
                ScrollBars = ScrollBars.Vertical,
                Height = 60
            };
            mainLayout.Controls.Add(DescriptionTextBox, 1, 1);

            // ===== PRICE =====
            var priceLabel = new Label
            {
                Text = "Price ($):",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainLayout.Controls.Add(priceLabel, 0, 2);

            PriceTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 5, 0, 5),
                Text = "0.00"
            };
            PriceTextBox.KeyPress += NumericTextBox_KeyPress;
            mainLayout.Controls.Add(PriceTextBox, 1, 2);

            // ===== QUANTITY =====
            var quantityLabel = new Label
            {
                Text = "Quantity:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainLayout.Controls.Add(quantityLabel, 0, 3);

            QuantityTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 5, 0, 5),
                Text = "0"
            };
            QuantityTextBox.KeyPress += IntegerTextBox_KeyPress;
            mainLayout.Controls.Add(QuantityTextBox, 1, 3);

            // ===== EMPTY ROW =====
            mainLayout.Controls.Add(new Panel(), 0, 4);

            // ===== BUTTONS PANEL =====
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 0),
                BackColor = Color.WhiteSmoke
            };

            // Cancel button
            var cancelButton = new Button
            {
                Text = "Cancel",
                Width = 100,
                Height = 35,
                DialogResult = DialogResult.Cancel,
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            buttonPanel.Controls.Add(cancelButton);

            // Save button
            var saveButton = new Button
            {
                Text = "Save",
                Width = 100,
                Height = 35,
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5),
                DialogResult = DialogResult.OK
            };
            saveButton.Click += SaveButton_Click;
            buttonPanel.Controls.Add(saveButton);

            mainLayout.Controls.Add(buttonPanel, 0, 5);
            mainLayout.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(mainLayout);
            this.AcceptButton = saveButton;
            this.CancelButton = cancelButton;

            // Load existing data if editing
            if (_isEditMode && _existingProduct != null)
            {
                NameTextBox.Text = _existingProduct.Name;
                DescriptionTextBox.Text = _existingProduct.Description;
                PriceTextBox.Text = _existingProduct.Price.ToString("F2");
                QuantityTextBox.Text = _existingProduct.Quantity.ToString();
            }
        }

        // Control declarations
        private TextBox NameTextBox = null!;
        private TextBox DescriptionTextBox = null!;
        private TextBox PriceTextBox = null!;
        private TextBox QuantityTextBox = null!;

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                this.DialogResult = DialogResult.None;
                return;
            }

            ProductName = NameTextBox.Text.Trim();
            ProductDescription = DescriptionTextBox.Text.Trim();
            ProductPrice = decimal.Parse(PriceTextBox.Text);
            ProductQuantity = int.Parse(QuantityTextBox.Text);
        }

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                errors.Add("Product name is required.");

            if (!decimal.TryParse(PriceTextBox.Text, out var price) || price < 0)
                errors.Add("Price must be a valid positive number.");

            if (!int.TryParse(QuantityTextBox.Text, out var quantity) || quantity < 0)
                errors.Add("Quantity must be a valid positive integer.");

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        private void NumericTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Allow numbers, decimal point, and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void IntegerTextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Allow only numbers and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }
    }
}
