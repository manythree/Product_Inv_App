namespace ProductInventoryApp.UI
{
    using ProductInventoryApp.Models;
    using ProductInventoryApp.Services;

    /// <summary>
    /// Main application form for inventory management.
    /// Provides UI for viewing, searching, adding, editing, and deleting products.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly IProductService _productService;
        private List<Product> _currentProducts;

        public MainForm(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _currentProducts = new List<Product>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Form properties
            this.Text = "Product Inventory Management System";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);
            this.BackColor = Color.WhiteSmoke;

            // Create main table layout
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10),
                BackColor = Color.WhiteSmoke
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ===== HEADER PANEL =====
            var headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.DarkSlateBlue,
                Padding = new Padding(10)
            };
            var headerLabel = new Label
            {
                Text = "Product Inventory Management",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };
            headerPanel.Controls.Add(headerLabel);
            mainLayout.Controls.Add(headerPanel, 0, 0);

            // ===== TOOLBAR PANEL =====
            var toolbarPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightGray,
                FlowDirection = FlowDirection.LeftToRight,
                AutoScroll = false,
                Padding = new Padding(5)
            };

            // Search label and textbox
            var searchLabel = new Label
            {
                Text = "Search by Name:",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 30,
                Margin = new Padding(5, 5, 0, 5)
            };
            toolbarPanel.Controls.Add(searchLabel);

            SearchTextBox = new TextBox
            {
                Width = 200,
                Height = 30,
                Margin = new Padding(5),
                Font = new Font("Segoe UI", 10)
            };
            SearchTextBox.TextChanged += SearchTextBox_TextChanged;
            toolbarPanel.Controls.Add(SearchTextBox);

            // Clear search button
            ClearSearchButton = new Button
            {
                Text = "Clear",
                Width = 80,
                Height = 30,
                Margin = new Padding(5),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            ClearSearchButton.Click += ClearSearchButton_Click;
            toolbarPanel.Controls.Add(ClearSearchButton);

            // Add product button
            AddProductButton = new Button
            {
                Text = "+ Add Product",
                Width = 120,
                Height = 30,
                Margin = new Padding(5),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            AddProductButton.Click += AddProductButton_Click;
            toolbarPanel.Controls.Add(AddProductButton);

            // Refresh button
            RefreshButton = new Button
            {
                Text = "Refresh",
                Width = 100,
                Height = 30,
                Margin = new Padding(5),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            RefreshButton.Click += RefreshButton_Click;
            toolbarPanel.Controls.Add(RefreshButton);

            mainLayout.Controls.Add(toolbarPanel, 0, 1);

            // ===== DATAGRIDVIEW PANEL =====
            var gridPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(5)
            };

            ProductsDataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Segoe UI", 10)
            };

            // Configure columns
            ProductsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50,
                ReadOnly = true
            });

            ProductsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Product Name",
                DataPropertyName = "Name",
                Width = 200,
                ReadOnly = true
            });

            ProductsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = "Description",
                Width = 250,
                ReadOnly = true
            });

            ProductsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "Price ($)",
                DataPropertyName = "Price",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            ProductsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                DataPropertyName = "Quantity",
                Width = 80,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // Action column
            var editButtonColumn = new DataGridViewButtonColumn
            {
                Name = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            ProductsDataGridView.Columns.Add(editButtonColumn);

            var deleteButtonColumn = new DataGridViewButtonColumn
            {
                Name = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            ProductsDataGridView.Columns.Add(deleteButtonColumn);

            ProductsDataGridView.CellClick += ProductsDataGridView_CellClick;
            gridPanel.Controls.Add(ProductsDataGridView);
            mainLayout.Controls.Add(gridPanel, 0, 2);

            this.Controls.Add(mainLayout);

            // Load initial data
            LoadProducts();
        }

        // Control declarations
        private TextBox SearchTextBox = null!;
        private Button ClearSearchButton = null!;
        private Button AddProductButton = null!;
        private Button RefreshButton = null!;
        private DataGridView ProductsDataGridView = null!;

        private void LoadProducts(string? searchTerm = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    _currentProducts = _productService.GetAllProducts().ToList();
                }
                else
                {
                    _currentProducts = _productService.SearchProducts(searchTerm).ToList();
                }

                BindDataToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataToGrid()
        {
            ProductsDataGridView.DataSource = null;
            ProductsDataGridView.DataSource = _currentProducts;
        }

        private void SearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            LoadProducts(SearchTextBox.Text);
        }

        private void ClearSearchButton_Click(object? sender, EventArgs e)
        {
            SearchTextBox.Clear();
            LoadProducts();
        }

        private void AddProductButton_Click(object? sender, EventArgs e)
        {
            var addForm = new AddEditProductForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _productService.CreateProduct(
                        addForm.ProductName,
                        addForm.ProductDescription,
                        addForm.ProductPrice,
                        addForm.ProductQuantity
                    );
                    LoadProducts();
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Invalid input: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            SearchTextBox.Clear();
            LoadProducts();
            MessageBox.Show("Products refreshed!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ProductsDataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var product = _currentProducts[e.RowIndex];
            var columnName = ProductsDataGridView.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
                EditProduct(product.Id);
            }
            else if (columnName == "Delete")
            {
                DeleteProduct(product.Id);
            }
        }

        private void EditProduct(int productId)
        {
            var product = _productService.GetProductById(productId);
            if (product == null)
            {
                MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var editForm = new AddEditProductForm(product);
            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _productService.UpdateProduct(
                        productId,
                        editForm.ProductName,
                        editForm.ProductDescription,
                        editForm.ProductPrice,
                        editForm.ProductQuantity
                    );
                    LoadProducts(SearchTextBox.Text);
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Invalid input: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteProduct(int productId)
        {
            var result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_productService.DeleteProduct(productId))
                    {
                        LoadProducts(SearchTextBox.Text);
                        MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
