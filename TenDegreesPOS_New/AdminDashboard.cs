using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Drawing2D;
using System.IO;
using TenDegreesPOS_New.Data;
using TenDegreesPOS_New.Models;
using TenDegreesPOS_New.Services;
using TenDegreesPOS_New.Data;

namespace TenDegreesPOS_New
{
    public partial class AdminDashboard : BaseDashboard
    {
        private Button? btnDashboard;
        private Button? btnProduct;
        private Button? btnStaff;
        private Button? btnIngredients;
        private Button? btnSupplier;
        private Button? btnReports;

        private List<Ingredient> allIngredientsList = new List<Ingredient>();

        // ============================================================
        //  RESTOCK QUEUE (Dashboard quick-order feature)
        // ============================================================
        private List<RestockQueueItem> restockQueue = new List<RestockQueueItem>();
        private Panel? pnlRestockBadge;
        private Label? lblRestockCount;
        private Button? btnOpenRestockQueue;

        // Tracks which supplier the batch flow is currently on.
        // Null when no batch is in progress.
        private int? currentBatchSupplierId = null;
        private List<int>? pendingBatchSupplierIds = null;

        private const decimal RestockBufferMultiplier = 1.0m; // Q5 = keep current formula (min - current)

        private ComboBox? cmbItemTypeFilter;

        private ComboBox? cmbItemType;

        private int? editingVariantIndex = null;

        private System.Windows.Forms.Timer? productRefreshTimer;

        // ---- NEW: Reorder + Packaging Variant fields ----
        private NumericUpDown? nudReorderPoint;
        private TabControl? tcIngredientFormTabs;
        private DataGridView? dgvPackagingVariants;
        private TextBox? txtVariantName;
        private NumericUpDown? nudVariantQty;
        private ComboBox? cmbVariantUnit;
        private NumericUpDown? nudVariantCost;
        private Button? btnAddVariant;
        private List<PackagingVariant> currentVariants = new List<PackagingVariant>();

        private string currentStockFilter = "All"; // Tracks "Low Stock" or "Out of Stock"

        private Button? btnMonitoring;
        // Order Cancellation Controls
        private Button? btnCancellations;
        private DataGridView? dgvCompletedOrders;
        private DataGridView? dgvCancellations;
        private DateTimePicker? dtpCancelFrom;
        private DateTimePicker? dtpCancelTo;
        private Button? btnFilterCancellations;
        private TextBox? txtSearchOrder;
        private Button? btnCancelOrderTransaction;  // For order cancellations
        private Button? btnViewArchived;

        // Size-specific ingredient quantity controls (for Product Management)
        private NumericUpDown? nudSmallQty;
        private NumericUpDown? nudMediumQty;
        private NumericUpDown? nudLargeQty;
        private Label? lblSmallCostValue;
        private Label? lblMediumCostValue;
        private Label? lblLargeCostValue;
        private Label? lblBasePriceNote;

        private DataGridView? dgvIngredientsTab;
        private DataGridView? dgvMaterialsTab;

        // Product Management Controls
        private TextBox? txtSearchProduct;
        private ComboBox? cmbCategory;
        private FlowLayoutPanel? flpProducts;
        private Panel? pnlProductForm;
        private TextBox? txtProductName;
        private TextBox? txtProductPrice;
        private TextBox? txtProductSmallPrice;
        private TextBox? txtProductMediumPrice;
        private TextBox? txtProductLargePrice;
        private CheckBox? chkHasSizes;
        private Panel? pnlSizePricing;
        private ComboBox? cmbProductCategory;
        private Button? btnSaveProduct;
        private Button? btnCancelProduct;  // For product management (only ONE declaration)
        private Button? btnNewProduct;
        private int? selectedProductId;
        private Product? selectedProduct;

        // Report Export Buttons
        private Button? btnExportSalesPDF;
        private Button? btnExportInventoryPDF;
        private Button? btnDailySalesReport;
        private Button? btnDailyInventoryReport;
        private Button? btnMonthlySalesReport;
        private Button? btnMonthlyInventoryReport;

        // Report Module Panel References
        private Panel? pnlDateRange;
        private Panel? pnlSummary;
        private Panel? pnlTotalSalesCard;
        private Panel? pnlProductsSoldCard;
        private Panel? pnlTransactionsCard;
        private Panel? pnlChartContainer;
        private Panel? pnlPerformanceContainer;
        private Panel? pnlTotalIngredientsCard;
        private Panel? pnlLowStockCard;
        private Panel? pnlOutOfStockCard;
        private Panel? pnlInventoryContainer;

        // Product Image Controls
        private PictureBox? picProductImage;
        private Button? btnSelectImage;
        private string? selectedImagePath;

        // Ingredient Management Controls (for Product tab)
        private DataGridView? dgvProductIngredients;
        private ComboBox? cmbIngredient;
        private NumericUpDown? nudIngredientQuantity;
        private ComboBox? cmbProductIngredientUnit;
        private Button? btnSetIngredient;
        private Button? btnRemoveIngredient;
        private Button? btnClearIngredients;
        private Button? btnSaveIngredients;
        private Button? btnCancelIngredients;
        private List<ProductIngredient>? currentProductIngredients;
        private Panel? pnlIngredientPanel;

        // Cost Summary Controls
        private Label? lblRawMaterialCost;
        private Label? lblTotalCost;

        // Staff Management Controls
        private TextBox? txtSearchStaff;
        private DataGridView? dgvStaff;
        private Panel? pnlStaffForm;
        private TextBox? txtStaffName;
        private TextBox? txtStaffEmail;
        private TextBox? txtStaffContact;
        private ComboBox? cmbStaffRole;
        private TextBox? txtStaffPassword;
        private Button? btnSaveStaff;
        private Button? btnCancelStaff;
        private int? selectedStaffId;

        // Inventory Library Controls
        private TextBox? txtSearchIngredient;
        private ComboBox? cmbInventoryFilter;  // NEW: For filtering Ingredients/Materials
        private DataGridView? dgvIngredientLibrary; // RESTORED: Single grid
        private Panel? pnlIngredientForm;
        private TextBox? txtIngredientName;
        private ComboBox? cmbIngredientUnit;
        private NumericUpDown? nudMinimumStock;
        private CheckBox? chkIngredientActive;
        private Button? btnSaveIngredient;
        private Button? btnCancelIngredient;
        private Button? btnDeleteIngredient;
        private NumericUpDown? nudAdjustQuantity;
        private ComboBox? cmbAdjustOperation;
        private int? selectedIngredientId;
        private Panel? pnlStockAdjustment;
        private Label? lblSelectedIngredient;

        // ---- NEW: unit system + EOQ fields (Ingredient form) ----
        private ComboBox? cmbIngredientCategory;
        private ComboBox? cmbIngredientDisplayUnit;
        private NumericUpDown? nudUnitCost;
        private NumericUpDown? nudHoldingCostPercent;
        private Label? lblBaseUnitHint;

        // Supplier Management Controls
        private TextBox? txtSearchSupplier;
        private DataGridView? dgvSuppliers;
        private Panel? pnlSupplierForm;
        private TextBox? txtSupplierName;
        private TextBox? txtSupplierContact;
        private TextBox? txtSupplierEmail;
        private TextBox? txtSupplierAddress;
        private ComboBox? cmbItemCategory;
        private Button? btnSaveSupplier;
        private Button? btnCancelSupplier;
        private int? selectedSupplierId;

        // Supplier Ingredient Assignment Controls
        private TabControl? tcSupplier;
        private CheckedListBox? clbSupplierIngredients;
        private Button? btnSaveSupplierIngredients;
        private Dictionary<int, List<int>> supplierIngredientsCache = new Dictionary<int, List<int>>();

        // Purchase Order Controls
        private ComboBox? cmbSupplierSelect;
        private DataGridView? dgvIngredientsForOrder;
        private NumericUpDown? nudOrderQuantity;
        private Button? btnAddToOrder;
        private DataGridView? dgvOrderCart;
        private Label? lblOrderTotal;
        private Button? btnSubmitOrder;
        private Button? btnCancelOrder;  // For purchase order clear cart
        private DataGridView? dgvPurchaseOrders;
        private List<PurchaseOrderCartItem> orderCart = new List<PurchaseOrderCartItem>();


        // DeepSeek theme colors
        private readonly Color DeepSeekBg = Color.FromArgb(25, 27, 31);
        private readonly Color DeepSeekSurface = Color.FromArgb(32, 35, 39);
        private readonly Color DeepSeekSidebar = Color.FromArgb(18, 20, 23);
        private readonly Color DeepSeekAccent = Color.FromArgb(76, 130, 250);
        private readonly Color DeepSeekAccentHover = Color.FromArgb(96, 150, 255);
        private readonly Color DeepSeekText = Color.FromArgb(236, 237, 238);
        private readonly Color DeepSeekTextMuted = Color.FromArgb(148, 155, 164);
        private readonly Color DeepSeekBorder = Color.FromArgb(47, 51, 58);
        private readonly Color DeepSeekHover = Color.FromArgb(42, 46, 52);
        private readonly Color DeepSeekSuccess = Color.FromArgb(16, 185, 129);
        private readonly Color DeepSeekWarning = Color.FromArgb(245, 158, 11);
        private readonly Color DeepSeekDanger = Color.FromArgb(239, 68, 68);
        private readonly Color DeepSeekInfo = Color.FromArgb(59, 130, 246);
        private readonly Color DeepSeekCard = Color.FromArgb(32, 35, 39);
        private readonly Color DeepSeekTableHeader = Color.FromArgb(18, 20, 23);
        private readonly Color DeepSeekTableRow = Color.FromArgb(32, 35, 39);
        private readonly Color DeepSeekTableRowAlt = Color.FromArgb(38, 41, 46);
        private readonly Color DeepSeekTableSelected = Color.FromArgb(56, 60, 70);

        public AdminDashboard(string username)
        {
            this.Size = new Size(1800, 1000);
            this.FormBorderStyle = FormBorderStyle.Sizable; // Adds the standard window border
            this.WindowState = FormWindowState.Maximized;   // Opens full screen

            InitializeComponent();
            SetUserInfo(username, "Admin");
            SetupAdminControls();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin Dashboard";
        }

        private void SetupAdminControls()
        {
            // Dashboard button at the TOP
            btnDashboard = CreateSidebarButton("📊 Dashboard", 10, BtnDashboard_Click!);
            btnProduct = CreateSidebarButton("📦 Product Management", 60, BtnProduct_Click!);
            btnIngredients = CreateSidebarButton("🥗 Inventory", 110, BtnIngredients_Click!);
            btnMonitoring = CreateSidebarButton("📦 Monitoring", 160, BtnMonitoring_Click!);
            btnStaff = CreateSidebarButton("👥 Staff Management", 210, BtnStaff_Click!);
            btnSupplier = CreateSidebarButton("🏭 Supplier", 260, BtnSupplier_Click!);
            btnReports = CreateSidebarButton("📊 Sales Analytics", 310, BtnReports_Click!);
            btnCancellations = CreateSidebarButton("🚫 Order Cancellations", 360, BtnCancellations_Click!);

            if (pnlSidebar != null)
            {
                pnlSidebar.Controls.AddRange(new Control[] {
                    btnDashboard, btnProduct, btnIngredients, btnStaff,
                    btnSupplier, btnReports, btnCancellations, btnMonitoring
                });
            }
        }

        #region Dashboard

        private void ShowDashboard()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            dbService.ProcessExpiredBatches();

            var batches = dbService.GetAllInventoryBatches();
            DateTime warningDate = DateTime.Today.AddDays(7);
            var expiringSoonCount = batches.Count(b => b.ExpirationDate.Date >= DateTime.Today && b.ExpirationDate.Date <= warningDate);

            if (expiringSoonCount > 0)
            {
                Panel pnlAlert = new Panel
                {
                    Location = new Point(30, 20),
                    Size = new Size(pnlContent.Width - 60, 40),
                    BackColor = Color.FromArgb(60, 45, 20), // Dark warning color
                    BorderStyle = BorderStyle.FixedSingle
                };
                Label lblAlert = new Label
                {
                    Text = $"⚠ ALERT: {expiringSoonCount} inventory batch(es) are expiring within the next 7 days! Check the Monitoring module.",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = DeepSeekWarning,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlAlert.Controls.Add(lblAlert);
                pnlContent.Controls.Add(pnlAlert);
            }
            // ▲▲▲ END ALERT ▲▲▲

            Label lblTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            pnlContent.AutoScroll = true;

            int currentY = 70;

            // ========== SECTION 1: Best Sellers (3 cards side by side) ==========
            Panel pnlBestSellers = CreateBestSellersPanel(currentY);
            pnlContent.Controls.Add(pnlBestSellers);
            currentY += pnlBestSellers.Height + 20;

            // ========== SECTION 2: Stock Overview (Full Width) ==========
            Panel pnlStockOverview = CreateStockOverviewPanelFullWidth(currentY);
            pnlContent.Controls.Add(pnlStockOverview);

            pnlContent.Controls.Add(lblTitle);

            RefreshRestockBadge();

            pnlContent.Resize += (s, e) => RefreshRestockBadge();
        }

        private Panel CreateBestSellersPanel(int yPosition)
        {
            Panel pnlContainer = new Panel
            {
                Location = new Point(30, yPosition),
                Size = new Size(pnlContent!.Width - 60, 200),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            int cardWidth = (pnlContainer.Width - 40) / 3;

            // ===== CARD 1: Best Seller of ALL TIME (replaces Today) =====
            Panel cardAllTime = CreateBestSellerCard(
                "🏆 Best Seller of All Time",
                GetBestSellerAllTime(),
                DeepSeekSuccess,
                0,
                cardWidth
            );
            pnlContainer.Controls.Add(cardAllTime);

            // ===== CARD 2: Best Seller Last 7 Days =====
            Panel card7Days = CreateBestSellerCard(
                "📅 Best Seller - Last 7 Days",
                GetBestSellerLast7Days(),
                DeepSeekAccent,
                cardWidth + 20,
                cardWidth
            );
            pnlContainer.Controls.Add(card7Days);

            // ===== CARD 3: Best Seller Last 30 Days =====
            Panel card30Days = CreateBestSellerCard(
                "📊 Best Seller - Last 30 Days",
                GetBestSellerLast30Days(),
                DeepSeekInfo,
                (cardWidth + 20) * 2,
                cardWidth
            );
            pnlContainer.Controls.Add(card30Days);

            pnlContainer.Resize += (s, e) =>
            {
                int newCardWidth = (pnlContainer.Width - 40) / 3;

                cardAllTime.Width = newCardWidth;
                card7Days.Width = newCardWidth;
                card30Days.Width = newCardWidth;

                card7Days.Left = newCardWidth + 20;
                card30Days.Left = (newCardWidth + 20) * 2;
            };

            return pnlContainer;
        }

        private (string ProductName, int Quantity, decimal Revenue)? GetBestSellerAllTime()
        {
            try
            {
                var allTransactions = dbService.GetAllTransactions();
                var transactions = allTransactions.Where(t => t.Status == "Completed" || t.Status == "Fulfilled").ToList();

                if (!allTransactions.Any()) return null;

                var productSales = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();
                
                foreach (var transaction in allTransactions)
                {
                    if (transaction.TransactionItems != null)
                    {
                        foreach (var item in transaction.TransactionItems)
                        {
                            string productName = item.Product?.Name ?? "Unknown Product";
                            if (productName == "Unknown Product" && item.ProductId > 0)
                            {
                                var product = dbService.GetProductById(item.ProductId);
                                productName = product?.Name ?? $"Product #{item.ProductId}";
                            }

                            if (productSales.ContainsKey(item.ProductId))
                            {
                                var existing = productSales[item.ProductId];
                                productSales[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                            }
                            else
                            {
                                productSales[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                            }
                        }
                    }
                }

                if (!productSales.Any()) return null;

                var bestSeller = productSales.OrderByDescending(p => p.Value.Quantity).First();
                return (bestSeller.Value.Name, bestSeller.Value.Quantity, bestSeller.Value.Revenue);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting best seller all time: {ex.Message}");
                return null;
            }
        }
        private Panel CreateBestSellerCard(string title, (string ProductName, int Quantity, decimal Revenue)? data, Color accentColor, int xPosition, int width)
        {
            Panel card = new Panel
            {
                Location = new Point(xPosition, 0),
                Size = new Size(width, 180),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None
            };

            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(accentColor, 3)) e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
                using (Pen pen = new Pen(DeepSeekBorder)) e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            Label lblCardTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(15, 15),
                AutoSize = true
            };
            card.Controls.Add(lblCardTitle);

            // ▼▼▼ FIX: Always display the values, defaulting to 0 if null ▼▼▼
            string displayName = data?.ProductName ?? "No sales yet";
            int displayQty = data?.Quantity ?? 0;
            decimal displayRevenue = data?.Revenue ?? 0;

            Label lblProductName = new Label
            {
                Text = displayName,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = data.HasValue ? DeepSeekText : DeepSeekTextMuted,
                Location = new Point(15, 50),
                Size = new Size(card.Width - 30, 50),
                AutoEllipsis = true
            };
            card.Controls.Add(lblProductName);

            Label lblQuantity = new Label
            {
                Text = $"{displayQty} sold",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = data.HasValue ? accentColor : DeepSeekTextMuted,
                Location = new Point(15, 105),
                AutoSize = true
            };
            card.Controls.Add(lblQuantity);

            Label lblRevenue = new Label
            {
                Text = $"Revenue: ₱{displayRevenue:N2}",
                Font = new Font("Segoe UI", 11),
                ForeColor = data.HasValue ? DeepSeekSuccess : DeepSeekTextMuted,
                Location = new Point(15, 135),
                AutoSize = true
            };
            card.Controls.Add(lblRevenue);
            // ▲▲▲ END OF FIX ▲▲▲

            return card;
        }

        private (string ProductName, int Quantity, decimal Revenue)? GetBestSellerToday()
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime endOfDay = today.AddDays(1).AddSeconds(-1);

                // ▼▼▼ THIS LINE WAS MISSING ▼▼▼
                var allTransactions = dbService.GetAllTransactions();
                // ▲▲▲ END OF FIX ▲▲▲

                var todayTransactions = allTransactions
                    .Where(t => t.TransactionDate >= today && t.TransactionDate <= endOfDay
                             && (t.Status == "Completed" || t.Status == "Fulfilled"))
                    .ToList();

                if (!todayTransactions.Any()) return null;

                var productSales = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();

                foreach (var transaction in todayTransactions)
                {
                    if (transaction.TransactionItems != null)
                    {
                        foreach (var item in transaction.TransactionItems)
                        {
                            string productName = item.Product?.Name ?? "Unknown Product";
                            if (productName == "Unknown Product" && item.ProductId > 0)
                            {
                                var product = dbService.GetProductById(item.ProductId);
                                productName = product?.Name ?? $"Product #{item.ProductId}";
                            }

                            if (productSales.ContainsKey(item.ProductId))
                            {
                                var existing = productSales[item.ProductId];
                                productSales[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                            }
                            else
                            {
                                productSales[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                            }
                        }
                    }
                }

                if (!productSales.Any()) return null;

                var bestSeller = productSales.OrderByDescending(p => p.Value.Quantity).First();
                return (bestSeller.Value.Name, bestSeller.Value.Quantity, bestSeller.Value.Revenue);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting best seller today: {ex.Message}");
                return null;
            }
        }

        private (string ProductName, int Quantity, decimal Revenue)? GetBestSellerLast7Days()
        {
            try
            {
                DateTime endDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                DateTime startDate = DateTime.Today.AddDays(-6); // Last 7 days including today

                // ▼▼▼ ADD THIS LINE ▼▼▼
                var allTransactions = dbService.GetAllTransactions();
                // ▲▲▲ END OF ADDITION ▲▲▲

                var transactions = allTransactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate
                             && (t.Status == "Completed" || t.Status == "Fulfilled"))
                    .ToList();

                if (!transactions.Any()) return null;

                var productSales = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();

                foreach (var transaction in transactions)
                {
                    if (transaction.TransactionItems != null)
                    {
                        foreach (var item in transaction.TransactionItems)
                        {
                            string productName = item.Product?.Name ?? "Unknown Product";
                            if (productName == "Unknown Product" && item.ProductId > 0)
                            {
                                var product = dbService.GetProductById(item.ProductId);
                                productName = product?.Name ?? $"Product #{item.ProductId}";
                            }

                            if (productSales.ContainsKey(item.ProductId))
                            {
                                var existing = productSales[item.ProductId];
                                productSales[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                            }
                            else
                            {
                                productSales[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                            }
                        }
                    }
                }

                if (!productSales.Any()) return null;

                var bestSeller = productSales.OrderByDescending(p => p.Value.Quantity).First();
                return (bestSeller.Value.Name, bestSeller.Value.Quantity, bestSeller.Value.Revenue);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting best seller last 7 days: {ex.Message}");
                return null;
            }
        }

        private (string ProductName, int Quantity, decimal Revenue)? GetBestSellerLast30Days()
        {
            try
            {
                DateTime endDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                DateTime startDate = DateTime.Today.AddDays(-29); // Last 30 days including today

                var allTransactions = dbService.GetAllTransactions();
                var transactions = allTransactions.Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate && (t.Status == "Completed" || t.Status == "Fulfilled")).ToList();

                if (!transactions.Any()) return null;

                var productSales = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();

                foreach (var transaction in transactions)
                {
                    if (transaction.TransactionItems != null)
                    {
                        foreach (var item in transaction.TransactionItems)
                        {
                            string productName = item.Product?.Name ?? "Unknown Product";
                            if (productName == "Unknown Product" && item.ProductId > 0)
                            {
                                var product = dbService.GetProductById(item.ProductId);
                                productName = product?.Name ?? $"Product #{item.ProductId}";
                            }

                            if (productSales.ContainsKey(item.ProductId))
                            {
                                var existing = productSales[item.ProductId];
                                productSales[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                            }
                            else
                            {
                                productSales[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                            }
                        }
                    }
                }

                if (!productSales.Any()) return null;

                var bestSeller = productSales.OrderByDescending(p => p.Value.Quantity).First();
                return (bestSeller.Value.Name, bestSeller.Value.Quantity, bestSeller.Value.Revenue);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting best seller last 30 days: {ex.Message}");
                return null;
            }
        }

        private void BtnMonitoring_Click(object sender, EventArgs e) => ShowMonitoringModule();

        private void ShowMonitoringModule()
        {
            dbService.ProcessExpiredBatches();

            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            Label lblTitle = new Label
            {
                Text = "Inventory Monitoring",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            TabControl tcMonitoring = new FlatTabControl
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100),
                Font = new Font("Segoe UI", 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Create Tabs
            TabPage tpNearlyExpired = new TabPage("  ⚠ Nearly Expired  ") { BackColor = DeepSeekBg };
            TabPage tpExpired = new TabPage("  ❌ For Disposal  ") { BackColor = DeepSeekBg };
            TabPage tpDisposal = new TabPage("  🗑 Disposal Records  ") { BackColor = DeepSeekBg };

            // Setup the disposal grid
            var disposalGrid = CreateDataGridView(new Point(15, 15), new Size(tpDisposal.Width - 30, tpDisposal.Height - 30));
            disposalGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            disposalGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            disposalGrid.Columns.Add("Item", "Item Name");
            disposalGrid.Columns.Add("Qty", "Quantity");
            disposalGrid.Columns.Add("Expired", "Expired On");
            disposalGrid.Columns.Add("Date", "Disposed On");
            disposalGrid.Columns.Add("By", "Disposed By");
            disposalGrid.Columns.Add("Reason", "Reason");

            var records = dbService.GetAllDisposalRecords();
            foreach (var r in records)
            {
                disposalGrid.Rows.Add(
                    r.IngredientName,
                    $"{r.Quantity:F1} {r.Unit}",
                    r.ExpirationDate.ToString("MMM dd, yyyy"),
                    r.DisposalDate.ToString("MMM dd, yyyy HH:mm"),
                    r.DisposedByUser?.FullName ?? r.DisposedByUser?.Username ?? "Unknown",
                    r.Reason ?? "-"
                );
            }
            tpDisposal.Controls.Add(disposalGrid);

            // Build contents for each tab (This MUST happen before adding to the TabControl)
            SetupMonitoringGrid(tpNearlyExpired, "NearlyExpired");
            SetupMonitoringGrid(tpExpired, "Expired");

            // Add to TabControl ONCE
            tcMonitoring.TabPages.AddRange(new TabPage[] { tpNearlyExpired, tpExpired, tpDisposal });

            StyleTabControl(tcMonitoring);

            pnlContent.Controls.AddRange(new Control[] { lblTitle, tcMonitoring });

            // Refresh when resized
            pnlContent.Resize += (s, e) => tcMonitoring.Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100);
        }

        private void SetupMonitoringGrid(TabPage tab, string filterType)
        {
            DataGridView dgv = CreateDataGridView(new Point(15, 15), new Size(tab.Width - 30, tab.Height - 30));
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns.Add("Name", "Item Name");
            dgv.Columns.Add("Quantity", "Quantity");
            dgv.Columns.Add("Unit", "Unit");
            dgv.Columns.Add("ExpDate", "Expiration Date");
            dgv.Columns.Add("Status", "Status");

            dgv.Columns["Name"].FillWeight = 30;
            dgv.Columns["Quantity"].FillWeight = 12;
            dgv.Columns["Unit"].FillWeight = 8;
            dgv.Columns["ExpDate"].FillWeight = 18;
            dgv.Columns["Status"].FillWeight = 22;

            DateTime today = DateTime.Today;
            DateTime warningDate = today.AddDays(14); // 2 Week Notification

            if (filterType == "NearlyExpired" || filterType == "Expired")
            {
                // Use batches for expiration tracking
                var batches = dbService.GetAllInventoryBatches();

                if (filterType == "Expired")
                {
                    // Show items that expired TODAY or earlier
                    batches = batches
                        .Where(b => b.ExpirationDate.Date <= DateTime.Today && b.Quantity > 0)
                        .OrderByDescending(b => b.ExpirationDate)
                        .ToList();

                    // ▼▼▼ ADD DISPOSE BUTTON COLUMN ▼▼▼
                    DataGridViewButtonColumn btnDisposeCol = new DataGridViewButtonColumn
                    {
                        Name = "DisposeBtn",
                        HeaderText = "",
                        Text = "Dispose",
                        UseColumnTextForButtonValue = true,
                        FlatStyle = FlatStyle.Flat,
                        Width = 90
                    };
                    btnDisposeCol.DefaultCellStyle.BackColor = DeepSeekDanger;
                    btnDisposeCol.DefaultCellStyle.ForeColor = DeepSeekText;
                    btnDisposeCol.DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 100, 100);
                    btnDisposeCol.DefaultCellStyle.SelectionForeColor = DeepSeekText;
                    dgv.Columns.Add(btnDisposeCol);

                    dgv.CellClick += (s, ev) =>
                    {
                        if (ev.RowIndex >= 0 && dgv.Columns[ev.ColumnIndex].Name == "DisposeBtn")
                        {
                            var row = dgv.Rows[ev.RowIndex];
                            var batch = row.Tag as InventoryBatch;
                            if (batch != null) ShowDisposalDialog(batch);
                        }
                    };
                    // ▲▲▲ END OF ADDITION ▲▲▲
                }
                else
                {
                    // Show items expiring within the next 2 weeks (not yet expired)
                    batches = batches
                        .Where(b => b.ExpirationDate.Date > DateTime.Today && b.ExpirationDate.Date <= warningDate && b.Quantity > 0)
                        .OrderBy(b => b.ExpirationDate)
                        .ToList();
                }

                foreach (var batch in batches)
                {
                    if (batch.Inventory?.Ingredient == null) continue;

                    bool addRow = false;
                    string status = "";
                    Color statusColor = DeepSeekText;

                    if (filterType == "NearlyExpired")
                    {
                        int daysLeft = (batch.ExpirationDate.Date - today).Days;
                        if (daysLeft == 0)
                            status = "Expires Today!";
                        else if (daysLeft == 1)
                            status = "Expires Tomorrow!";
                        else
                            status = $"Expiring in {daysLeft} Days";

                        statusColor = daysLeft <= 1 ? DeepSeekDanger : DeepSeekWarning;
                        addRow = true;
                    }
                    else if (filterType == "Expired")
                    {
                        int daysExpired = (today - batch.ExpirationDate.Date).Days;
                        if (daysExpired == 0)
                            status = "EXPIRES TODAY - Dispose Now";
                        else if (daysExpired == 1)
                            status = "Expired Yesterday";
                        else
                            status = $"Expired {daysExpired} Days Ago";

                        statusColor = DeepSeekDanger;
                        addRow = true;
                    }

                    if (addRow)
                    {
                        int rowIndex = dgv.Rows.Add(
                            batch.Inventory.Ingredient.Name,
                            $"{batch.Quantity:F1}",
                            batch.Inventory.Unit,
                            batch.ExpirationDate.ToString("MMM dd, yyyy"),
                            status
                        );

                        // Attach the batch object so Dispose button knows which row
                        dgv.Rows[rowIndex].Tag = batch;
                        dgv.Rows[rowIndex].Cells["Status"].Style.ForeColor = statusColor;
                        dgv.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            }
            else
            {
                // Use standard inventory for Stock Levels & Damaged
                var inventory = dbService.GetAllInventory();

                foreach (var item in inventory)
                {
                    if (item.Ingredient == null) continue;

                    string status = "";
                    Color statusColor = DeepSeekText;
                    bool addRow = false;

                    if (filterType == "StockLevels" && item.Quantity <= item.Ingredient.MinimumStock)
                    {
                        addRow = true;
                        status = item.Quantity <= 0 ? "Out of Stock" : "Low Stock";
                        statusColor = item.Quantity <= 0 ? DeepSeekDanger : DeepSeekWarning;
                    }
                    else if (filterType == "Damaged" && item.DamagedQuantity > 0)
                    {
                        addRow = true;
                        status = "Damaged";
                        statusColor = DeepSeekDanger;
                    }

                    if (addRow)
                    {
                        decimal displayQty = filterType == "Damaged" ? item.DamagedQuantity : item.Quantity;
                        int rowIndex = dgv.Rows.Add(
                            item.Ingredient.Name,
                            $"{displayQty:F1}",
                            item.Unit,
                            "-",
                            status
                        );

                        dgv.Rows[rowIndex].Cells["Status"].Style.ForeColor = statusColor;
                        dgv.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    }
                }
            }

            if (dgv.Rows.Count == 0)
            {
                dgv.Rows.Add("No items found in this category.", "", "", "", "");
                dgv.Rows[0].DefaultCellStyle.ForeColor = DeepSeekTextMuted;
                dgv.Rows[0].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            }

            tab.Controls.Add(dgv);

            tab.Resize += (s, e) => {
                dgv.Width = tab.Width - 30;
                dgv.Height = tab.Height - 30;
            };
        }

        private void ShowDisposalDialog(Ingredient ingredient)
        {
            var inventory = dbService.GetInventoryForIngredient(ingredient.Id);
            decimal currentStock = inventory?.Quantity ?? 0;

            if (currentStock <= 0)
            {
                MessageBox.Show($"There is no stock of '{ingredient.Name}' to dispose.", "No Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = $"Dispose Item - {ingredient.Name}";
                dialog.Size = new Size(420, 320);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = DeepSeekSurface;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label lblName = new Label { Text = $"Item: {ingredient.Name}", Location = new Point(20, 20), AutoSize = true, ForeColor = DeepSeekText, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
                Label lblStock = new Label { Text = $"Available Stock: {currentStock:F1} {ingredient.Unit}", Location = new Point(20, 50), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10) };

                Label lblQty = new Label { Text = "Quantity to Dispose:", Location = new Point(20, 90), AutoSize = true, ForeColor = DeepSeekTextMuted };
                NumericUpDown nudQty = new NumericUpDown { Location = new Point(160, 87), Size = new Size(100, 30), Minimum = 0.1m, Maximum = currentStock, Value = currentStock, DecimalPlaces = 2, BackColor = DeepSeekBg, ForeColor = DeepSeekText, Font = new Font("Segoe UI", 11) };

                Label lblUnit = new Label { Text = ingredient.Unit, Location = new Point(270, 90), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10) };

                Label lblReason = new Label { Text = "Reason:", Location = new Point(20, 135), AutoSize = true, ForeColor = DeepSeekTextMuted };
                TextBox txtReason = new TextBox { Location = new Point(160, 132), Size = new Size(220, 30), PlaceholderText = "e.g., Bottle broke, Damaged in storage", BackColor = DeepSeekBg, ForeColor = DeepSeekText, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10) };

                Button btnConfirm = new Button { Text = "Confirm Disposal", Location = new Point(80, 220), Size = new Size(160, 40), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Cancel", Location = new Point(260, 220), Size = new Size(100, 40), BackColor = DeepSeekTextMuted, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), DialogResult = DialogResult.Cancel };

                dialog.Controls.AddRange(new Control[] { lblName, lblStock, lblQty, nudQty, lblUnit, lblReason, txtReason, btnConfirm, btnCancel });

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int invId = inventory.Id;
                        dbService.LogDisposal(invId, nudQty.Value, userId, txtReason.Text);
                        MessageBox.Show("Item disposed successfully. Stock has been reduced.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadIngredientLibrary();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ShowDisposalDialog(InventoryBatch batch)
        {
            if (batch?.Inventory?.Ingredient == null) return;

            using (Form dialog = new Form())
            {
                dialog.Text = $"Dispose - {batch.Inventory.Ingredient.Name}";
                dialog.Size = new Size(420, 320);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = DeepSeekSurface;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label lblName = new Label { Text = $"Item: {batch.Inventory.Ingredient.Name}", Location = new Point(20, 20), AutoSize = true, ForeColor = DeepSeekText, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
                Label lblBatch = new Label { Text = $"Batch Qty: {batch.Quantity:F1} {batch.Inventory.Unit}", Location = new Point(20, 50), AutoSize = true, ForeColor = DeepSeekTextMuted };
                Label lblExp = new Label { Text = $"Expired On: {batch.ExpirationDate:MMM dd, yyyy}", Location = new Point(20, 75), AutoSize = true, ForeColor = DeepSeekDanger };

                Label lblQty = new Label { Text = "Dispose Qty:", Location = new Point(20, 110), AutoSize = true, ForeColor = DeepSeekTextMuted };
                NumericUpDown nudQty = new NumericUpDown { Location = new Point(150, 107), Size = new Size(100, 30), Minimum = 0.1m, Maximum = batch.Quantity, Value = batch.Quantity, DecimalPlaces = 2, BackColor = DeepSeekBg, ForeColor = DeepSeekText };

                Label lblReason = new Label { Text = "Reason:", Location = new Point(20, 150), AutoSize = true, ForeColor = DeepSeekTextMuted };
                TextBox txtReason = new TextBox { Location = new Point(150, 147), Size = new Size(200, 30), PlaceholderText = "e.g., Expired", BackColor = DeepSeekBg, ForeColor = DeepSeekText, BorderStyle = BorderStyle.FixedSingle };

                Button btnConfirm = new Button { Text = "Confirm Dispose", Location = new Point(100, 200), Size = new Size(150, 40), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Cancel", Location = new Point(260, 200), Size = new Size(100, 40), BackColor = DeepSeekTextMuted, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };

                dialog.Controls.AddRange(new Control[] { lblName, lblBatch, lblExp, lblQty, nudQty, lblReason, txtReason, btnConfirm, btnCancel });

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        dbService.DisposeBatch(batch.Id, nudQty.Value, userId, txtReason.Text);
                        MessageBox.Show("Item disposed successfully. Moved to Disposal Records.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShowMonitoringModule(); // Refresh
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private Panel CreateStockOverviewPanelFullWidth(int yPosition)
        {
            Panel pnlStock = new Panel
            {
                Location = new Point(30, yPosition),
                Size = new Size(pnlContent!.Width - 60, 500),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true
            };
            pnlStock.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlStock.Width - 1, pnlStock.Height - 1);
                }
            };

            Label lblStockTitle = new Label
            {
                Text = "Stock Overview",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlStock.Controls.Add(lblStockTitle);

            // Legend
            Label lblLegend = new Label
            {
                Text = "● In Stock   ● Low Stock   ● Out of Stock   ● On Order   ● Partially Received",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(180, 22),
                AutoSize = true
            };
            pnlStock.Controls.Add(lblLegend);

            // Grid
            DataGridView dgvStock = CreateDataGridView(new Point(15, 55), new Size(pnlStock.Width - 30, pnlStock.Height - 75));
            dgvStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvStock.Columns.Add("Name", "Ingredient Name");
            dgvStock.Columns.Add("CurrentStock", "Current Stock");
            dgvStock.Columns.Add("MinStock", "Min Stock");
            dgvStock.Columns.Add("Status", "Status");

            DataGridViewButtonColumn btnOrderCol = new DataGridViewButtonColumn
            {
                Name = "OrderBtn",
                HeaderText = "",
                Text = "Order",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                Width = 90
            };
            btnOrderCol.DefaultCellStyle.BackColor = DeepSeekAccent;
            btnOrderCol.DefaultCellStyle.ForeColor = DeepSeekText;
            btnOrderCol.DefaultCellStyle.SelectionBackColor = DeepSeekAccentHover;
            btnOrderCol.DefaultCellStyle.SelectionForeColor = DeepSeekText;
            dgvStock.Columns.Add(btnOrderCol);

            dgvStock.Columns["Name"].FillWeight = 35;
            dgvStock.Columns["CurrentStock"].FillWeight = 18;
            dgvStock.Columns["MinStock"].FillWeight = 18;
            dgvStock.Columns["Status"].FillWeight = 20;
            dgvStock.Columns["OrderBtn"].FillWeight = 9;

            dgvStock.CellClick += DgvStock_CellClick!;

            LoadStockOverviewRows(dgvStock);

            pnlStock.Controls.Add(dgvStock);
            return pnlStock;
        }

        private void LoadStockOverviewRows(DataGridView dgvStock)
        {
            dgvStock.Rows.Clear();

            var ingredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();
            var inventory = dbService.GetAllInventory();

            // Get set of ingredients that are "on order" (Q1 = derive from PurchaseOrders)
            var (pendingIds, partialIds) = GetOnOrderIngredientIds();

            foreach (var ingredient in ingredients)
            {
                var stock = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                decimal currentStock = stock?.Quantity ?? 0;

                decimal lowStockThreshold = ingredient.MinimumStock * 0.5m;

                bool isOnOrder = pendingIds.Contains(ingredient.Id);
                bool isPartial = partialIds.Contains(ingredient.Id);

                // Determine status label + base color
                string status;
                Color statusColor;

                if (currentStock <= 0)
                {
                    status = "Out of Stock";
                    statusColor = DeepSeekDanger;
                }
                else if (currentStock <= lowStockThreshold)
                {
                    status = "Low Stock";
                    statusColor = DeepSeekWarning;
                }
                else
                {
                    // Not low — skip unless it's on order (so admin can still see it)
                    if (!isOnOrder && !isPartial) continue;
                    status = "In Stock";
                    statusColor = DeepSeekSuccess;
                }

                // Q2 = B: partially received gets its own label/color
                if (isPartial)
                {
                    status = "Partially Received";
                    statusColor = Color.FromArgb(20, 184, 166); // teal
                }
                else if (isOnOrder)
                {
                    status = "On Order";
                    statusColor = DeepSeekInfo; // blue
                }

                int rowIndex = dgvStock.Rows.Add(
    ingredient.Name,
    $"{currentStock:F1} {ingredient.Unit ?? "kg"}",
    $"{ingredient.MinimumStock} {ingredient.Unit ?? "kg"}",
    status,
    "Order"
);

                var row = dgvStock.Rows[rowIndex];
                row.Tag = ingredient;
                row.Cells["Status"].Style.ForeColor = statusColor;
                row.Cells["Status"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                // Tint the whole row when on order / partial (Q4 of earlier plan)
                if (isPartial)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(24, 48, 46);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 240, 235);
                }
                else if (isOnOrder)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(22, 34, 54);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(200, 220, 255);
                }

                // Store the Order button's styling hint
                row.Cells["OrderBtn"].Style.BackColor = isOnOrder || isPartial ? DeepSeekTextMuted : DeepSeekAccent;
                row.Cells["OrderBtn"].Style.ForeColor = DeepSeekText;
                row.Cells["OrderBtn"].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (dgvStock.Rows.Count == 0)
            {
                dgvStock.Rows.Add("All ingredients are sufficiently stocked", "", "", "", "");
                dgvStock.Rows[0].Cells["OrderBtn"].ReadOnly = true;
            }
        }


        /// <summary>
        /// Scans all Pending and Partially Received POs and returns:
        ///   pendingIds   — ingredients with at least one Pending PO (not yet received at all)
        ///   partialIds   — ingredients with at least one Partially Received PO
        /// An ingredient can be in both sets if it appears in multiple POs; the partial
        /// state takes visual precedence.
        /// </summary>
        private (HashSet<int> pendingIds, HashSet<int> partialIds) GetOnOrderIngredientIds()
        {
            var pendingIds = new HashSet<int>();
            var partialIds = new HashSet<int>();

            try
            {
                var pos = dbService.GetAllPurchaseOrders()
                    .Where(po => po.Status == "Pending" || po.Status == "Partially Received")
                    .ToList();

                foreach (var po in pos)
                {
                    if (po.PurchaseOrderItems == null) continue;
                    foreach (var item in po.PurchaseOrderItems)
                    {
                        if (po.Status == "Partially Received")
                            partialIds.Add(item.IngredientId);
                        else
                            pendingIds.Add(item.IngredientId);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetOnOrderIngredientIds error: {ex.Message}");
            }

            return (pendingIds, partialIds);
        }

        private void DgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgv = sender as DataGridView;
            if (dgv == null) return;
            if (dgv.Columns[e.ColumnIndex].Name != "OrderBtn") return;

            var row = dgv.Rows[e.RowIndex];
            if (row.Tag is not Ingredient ingredient) return;

            ShowRestockDialog(ingredient);
        }

        private void ShowRestockDialog(Ingredient ingredient)
        {
            // Gather current stock info
            var inv = dbService.GetInventoryForIngredient(ingredient.Id);
            decimal currentStock = inv?.Quantity ?? 0;
            int minStock = ingredient.MinimumStock;
            decimal suggestedQty = Math.Max(0, (minStock * RestockBufferMultiplier) - currentStock);
            if (suggestedQty <= 0) suggestedQty = 1; // fallback if already above min

            // Get suppliers that carry this ingredient
            var allSuppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList();
            var suppliersForIngredient = new List<Supplier>();
            foreach (var s in allSuppliers)
            {
                var assigned = dbService.GetSupplierIngredients(s.Id);
                if (assigned.Contains(ingredient.Id))
                    suppliersForIngredient.Add(s);
            }

            // ▼▼▼ NEW LOGIC: If no supplier, immediately ask to assign one ▼▼▼
            if (suppliersForIngredient.Count == 0)
            {
                DialogResult result = MessageBox.Show(
                    $"'{ingredient.Name}' has no supplier assigned.\n\nWould you like to assign a supplier now?",
                    "No Suppliers", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (Form assignDialog = new Form())
                    {
                        assignDialog.Text = $"Assign Supplier to {ingredient.Name}";
                        assignDialog.Size = new Size(400, 250);
                        assignDialog.StartPosition = FormStartPosition.CenterParent;
                        assignDialog.BackColor = DeepSeekSurface;
                        assignDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                        assignDialog.MaximizeBox = false;
                        assignDialog.MinimizeBox = false;

                        Label lblInstruction = new Label
                        {
                            Text = "Select a supplier to link with this ingredient:",
                            Location = new Point(20, 20),
                            Size = new Size(340, 25),
                            ForeColor = DeepSeekText,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold)
                        };

                        ComboBox cmbAllSuppliers = new ComboBox
                        {
                            Location = new Point(20, 55),
                            Size = new Size(340, 30),
                            DropDownStyle = ComboBoxStyle.DropDownList,
                            BackColor = DeepSeekBg,
                            ForeColor = DeepSeekText,
                            Font = new Font("Segoe UI", 11)
                        };

                        foreach (var s in allSuppliers) cmbAllSuppliers.Items.Add(s);
                        cmbAllSuppliers.DisplayMember = "Name";
                        if (cmbAllSuppliers.Items.Count > 0) cmbAllSuppliers.SelectedIndex = 0;

                        Button btnAssign = new Button
                        {
                            Text = "Assign & Order",
                            Location = new Point(20, 110),
                            Size = new Size(160, 40),
                            BackColor = DeepSeekSuccess,
                            ForeColor = DeepSeekText,
                            FlatStyle = FlatStyle.Flat,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold),
                            DialogResult = DialogResult.OK
                        };

                        Button btnCancelAssign = new Button 
                        {
                            Text = "Cancel",
                            Location = new Point(200, 110),
                            Size = new Size(160, 40),
                            BackColor = DeepSeekDanger,
                            ForeColor = DeepSeekText,
                            FlatStyle = FlatStyle.Flat,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold),
                            DialogResult = DialogResult.Cancel
                        };

                        assignDialog.Controls.AddRange(new Control[] { lblInstruction, cmbAllSuppliers, btnAssign, btnCancelAssign }); // <-- Updated here


                        if (assignDialog.ShowDialog() == DialogResult.OK && cmbAllSuppliers.SelectedItem is Supplier selectedSupplier)
                        {
                            try
                            {
                                // Link the ingredient to the chosen supplier
                                var existingIngs = dbService.GetSupplierIngredients(selectedSupplier.Id);
                                if (!existingIngs.Contains(ingredient.Id))
                                {
                                    existingIngs.Add(ingredient.Id);
                                    dbService.SaveSupplierIngredients(selectedSupplier.Id, existingIngs);
                                }

                                // Jump straight to creating the PO
                                GoToSupplierPurchaseOrder(selectedSupplier.Id, ingredient.Id, suggestedQty);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error assigning supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                return; // Exit so the old dialog doesn't show
            }
            // ▲▲▲ END OF NEW LOGIC ▲▲▲

            bool singleSupplier = suppliersForIngredient.Count == 1;

            // Build the dialog
            Form dialog = new Form
            {
                Text = $"Order {ingredient.Name}",
                Size = new Size(520, 400),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = DeepSeekSurface,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            // --- Header info ---
            Label lblHeader = new Label
            {
                Text = ingredient.Name,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblStockInfo = new Label
            {
                Text = $"Current: {currentStock:F1} {ingredient.Unit ?? "kg"}   |   Minimum: {minStock} {ingredient.Unit ?? "kg"}",
                Font = new Font("Segoe UI", 10),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(20, 55),
                AutoSize = true
            };

            // --- Suggested qty ---
            Label lblSuggested = new Label
            {
                Text = $"Suggested quantity: {suggestedQty:F0} {ingredient.Unit ?? "kg"}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = DeepSeekAccent,
                Location = new Point(20, 85),
                AutoSize = true
            };

            // --- Supplier dropdown ---
            Label lblSupplier = new Label
            {
                Text = "Supplier:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(20, 125),
                AutoSize = true
            };

            ComboBox cmbSupplier = new ComboBox
            {
                Location = new Point(110, 122),
                Size = new Size(360, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 10)
            };

            foreach (var s in suppliersForIngredient)
            {
                cmbSupplier.Items.Add(s);
            }
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";

            // Q4 = A: only auto-select if exactly one supplier
            if (singleSupplier)
            {
                cmbSupplier.SelectedIndex = 0;
            }

            // --- Quantity spinner ---
            Label lblQty = new Label
            {
                Text = "Quantity:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(20, 170),
                AutoSize = true
            };

            NumericUpDown nudQty = new NumericUpDown
            {
                Location = new Point(110, 167),
                Size = new Size(140, 30),
                Minimum = 0.1m,
                Maximum = 100000m,
                DecimalPlaces = 1,
                Increment = 1m,
                Value = suggestedQty > 0 ? suggestedQty : 1m,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 11)
            };

            Label lblUnit = new Label
            {
                Text = ingredient.Unit ?? "kg",
                Font = new Font("Segoe UI", 10),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(260, 170),
                AutoSize = true
            };

            // --- Buttons ---
            Button btnOrderNow = new Button
            {
                Text = "Order Now",
                Location = new Point(20, 300),
                Size = new Size(140, 40),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Enabled = singleSupplier
            };

            Button btnAddQueue = new Button
            {
                Text = "Add to Queue",
                Location = new Point(175, 300),
                Size = new Size(160, 40),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Enabled = singleSupplier
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(350, 300),
                Size = new Size(120, 40),
                BackColor = DeepSeekTextMuted,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                DialogResult = DialogResult.Cancel
            };

            // Enable buttons when a supplier is chosen
            cmbSupplier.SelectedIndexChanged += (s, e) =>
            {
                bool ok = cmbSupplier.SelectedItem is Supplier;
                btnOrderNow.Enabled = ok;
                btnAddQueue.Enabled = ok;
            };

            // --- Order Now ---
            btnOrderNow.Click += (s, e) =>
            {
                if (cmbSupplier.SelectedItem is not Supplier chosen) return;

                // Stash the qty so it prefills in the PO tab
                decimal qty = nudQty.Value;
                dialog.Tag = qty;
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();

                // Reuse existing jump helper
                GoToSupplierPurchaseOrder(chosen.Id, ingredient.Id, qty);
            };

            // --- Add to Queue ---
            btnAddQueue.Click += (s, e) =>
            {
                if (cmbSupplier.SelectedItem is not Supplier chosen) return;

                AddToRestockQueue(
                    ingredient.Id,
                    ingredient.Name,
                    chosen.Id,
                    chosen.Name,
                    nudQty.Value,
                    ingredient.Unit ?? "kg"
                );

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            // Add all controls
            dialog.Controls.AddRange(new Control[] {
                lblHeader, lblStockInfo, lblSuggested,
                lblSupplier, cmbSupplier,
                lblQty, nudQty, lblUnit,
                btnOrderNow, btnAddQueue, btnCancel
            });

            dialog.ShowDialog();
        }

        private void AddToRestockQueue(int ingredientId, string ingredientName,
                               int supplierId, string supplierName,
                               decimal quantity, string unit)
        {
            var existing = restockQueue.FirstOrDefault(r =>
                r.IngredientId == ingredientId && r.SupplierId == supplierId);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                restockQueue.Add(new RestockQueueItem
                {
                    IngredientId = ingredientId,
                    IngredientName = ingredientName,
                    SupplierId = supplierId,
                    SupplierName = supplierName,
                    Quantity = quantity,
                    Unit = unit
                });
            }

            RefreshRestockBadge();
        }

        private void OpenRestockQueueInSupplierTab()
        {
            if (restockQueue.Count == 0) return;

            try
            {
                // Create a summary UI for the user to review before generating POs
                using (Form reviewDialog = new Form())
                {
                    reviewDialog.Text = "Review Restock Queue";
                    reviewDialog.Size = new Size(600, 500);
                    reviewDialog.StartPosition = FormStartPosition.CenterParent;
                    reviewDialog.BackColor = DeepSeekSurface;
                    reviewDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                    reviewDialog.MaximizeBox = false;
                    reviewDialog.MinimizeBox = false;

                    Label lblTitle = new Label { Text = "Consolidated Restock Queue", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(20, 20), AutoSize = true };
                    Label lblInfo = new Label { Text = "Review the grouped items below. One Purchase Order will be created per supplier.", Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted, Location = new Point(20, 50), AutoSize = true };

                    DataGridView dgvReview = new DataGridView
                    {
                        Location = new Point(20, 80),
                        Size = new Size(540, 300),
                        BackgroundColor = DeepSeekBg,
                        BorderStyle = BorderStyle.None,
                        RowHeadersVisible = false,
                        AllowUserToAddRows = false,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        Font = new Font("Segoe UI", 10),
                        ReadOnly = true,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        GridColor = DeepSeekBorder
                    };
                    dgvReview.EnableHeadersVisualStyles = false;
                    dgvReview.ColumnHeadersDefaultCellStyle.BackColor = DeepSeekSidebar;
                    dgvReview.ColumnHeadersDefaultCellStyle.ForeColor = DeepSeekText;
                    dgvReview.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgvReview.RowsDefaultCellStyle.BackColor = DeepSeekSurface;
                    dgvReview.RowsDefaultCellStyle.ForeColor = DeepSeekText;

                    dgvReview.Columns.Add("Supplier", "Supplier");
                    dgvReview.Columns.Add("Item", "Ingredient");
                    dgvReview.Columns.Add("Qty", "Order Qty");

                    foreach (var item in restockQueue)
                    {
                        dgvReview.Rows.Add(item.SupplierName, item.IngredientName, $"{item.Quantity:F1} {item.Unit}");
                    }

                    Button btnGenerate = new Button { Text = "Generate Purchase Orders", Location = new Point(20, 400), Size = new Size(220, 45), BackColor = DeepSeekSuccess, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatAppearance = { BorderSize = 0 } };
                    Button btnCancel = new Button { Text = "Cancel", Location = new Point(250, 400), Size = new Size(120, 45), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatAppearance = { BorderSize = 0 }, DialogResult = DialogResult.Cancel };

                    btnGenerate.Click += (s, e) =>
                    {
                        try
                        {
                            var groups = restockQueue.GroupBy(r => r.SupplierId).ToList();
                            int createdCount = 0;

                            foreach (var group in groups)
                            {
                                var supplierId = group.Key;

                                var order = new PurchaseOrder
                                {
                                    SupplierId = supplierId,
                                    CreatedBy = userId,
                                    Status = "Pending",
                                    Notes = "Auto-generated from Restock Queue"
                                };

                                var items = new List<(int ingredientId, string ingredientName, decimal boxes, decimal quantity, string unit, string boxDisplayName, decimal boxQuantityPerUnit, decimal unitPrice, int? packagingVariantId)>();

                                foreach (var qItem in group)
                                {
                                    var ing = dbService.GetIngredientById(qItem.IngredientId);
                                    if (ing == null) continue;

                                    PackagingVariant? variant = null;
                                    using (var context = new POSDbContext())
                                    {
                                        variant = context.PackagingVariants.FirstOrDefault(v => v.IngredientId == ing.Id);
                                    }

                                    decimal baseQtyPerPack = 1;
                                    int? variantId = null;
                                    string boxDisplay = "Bulk";
                                    string boxUnit = ing.Unit ?? "g";

                                    if (variant != null)
                                    {
                                        baseQtyPerPack = UnitConverter.ConvertToBase(variant.Quantity, variant.Unit, ing.Unit ?? "g");
                                        variantId = variant.Id;
                                        boxDisplay = variant.VariantName;
                                        boxUnit = variant.Unit;
                                    }

                                    decimal totalBaseQty = qItem.Quantity * baseQtyPerPack;

                                    items.Add((
                                        ingredientId: ing.Id,
                                        ingredientName: ing.Name,
                                        boxes: qItem.Quantity,
                                        quantity: totalBaseQty,
                                        unit: boxUnit,
                                        boxDisplayName: boxDisplay,
                                        boxQuantityPerUnit: baseQtyPerPack,
                                        unitPrice: variant?.Cost ?? 0,
                                        packagingVariantId: variantId
                                    ));
                                }

                                if (items.Count > 0)
                                {
                                    using (var isolatedDb = new DatabaseService())
                                    {
                                        isolatedDb.CreatePurchaseOrder(order, items);
                                    }
                                    createdCount++;
                                }
                            }

                            MessageBox.Show($"Successfully generated {createdCount} Purchase Order(s)!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            restockQueue.Clear();
                            reviewDialog.DialogResult = DialogResult.OK;
                            reviewDialog.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error generating orders: {ex.Message}\n\n{ex.InnerException?.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    };

                    reviewDialog.Controls.AddRange(new Control[] { lblTitle, lblInfo, dgvReview, btnGenerate, btnCancel });
                    reviewDialog.ShowDialog();
                }

                // ▼▼▼ MOVE THIS OUTSIDE THE USING BLOCK ▼▼▼
                // Now that the dialog is fully closed and disposed, we can safely navigate
                if (restockQueue.Count == 0)
                {
                    RefreshRestockBadge();
                    ShowSupplierManagement();
                    if (tcSupplier != null && tcSupplier.TabPages.Count > 3)
                    {
                        tcSupplier.SelectedIndex = 3;
                    }
                }
                // ▲▲▲ END OF FIX ▲▲▲
            }
            catch (Exception ex)
            {
                MessageBox.Show($"UI Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshRestockBadge()
        {
            if (pnlContent == null) return;

            int count = restockQueue.Count;

            // Q5 = A: only show when non-empty
            if (count == 0)
            {
                if (pnlRestockBadge != null)
                {
                    // If it's still parented, just hide it. If orphaned, dispose and null it.
                    if (pnlContent.Controls.Contains(pnlRestockBadge))
                        pnlRestockBadge.Visible = false;
                    else
                    {
                        pnlRestockBadge.Dispose();
                        pnlRestockBadge = null;
                        lblRestockCount = null;
                    }
                }
                return;
            }

            // Recreate if null OR if it was orphaned by pnlContent.Controls.Clear()
            if (pnlRestockBadge == null || !pnlContent.Controls.Contains(pnlRestockBadge))
            {
                // Dispose old orphan if we have one
                pnlRestockBadge?.Dispose();

                pnlRestockBadge = new Panel
                {
                    Size = new Size(240, 60),
                    BackColor = DeepSeekAccent,
                    BorderStyle = BorderStyle.None,
                    Cursor = Cursors.Hand
                };
                pnlRestockBadge.Paint += (s, e) =>
                {
                    using (Pen pen = new Pen(DeepSeekText, 2))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, pnlRestockBadge.Width - 1, pnlRestockBadge.Height - 1);
                    }
                };

                lblRestockCount = new Label
                {
                    Text = "",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = DeepSeekText,
                    Location = new Point(12, 10),
                    Size = new Size(220, 40),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent
                };
                pnlRestockBadge.Controls.Add(lblRestockCount);

                pnlRestockBadge.Click += (s, e) => OpenRestockQueueInSupplierTab();
                lblRestockCount.Click += (s, e) => OpenRestockQueueInSupplierTab();

                pnlContent.Controls.Add(pnlRestockBadge);
            }

            lblRestockCount!.Text = $"📦 Restock Queue ({count})\nTap to review & order";

            pnlRestockBadge.Location = new Point(
                pnlContent.ClientSize.Width - pnlRestockBadge.Width - 20,
                pnlContent.ClientSize.Height - pnlRestockBadge.Height - 20
            );
            pnlRestockBadge.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            pnlRestockBadge.BringToFront();
            pnlRestockBadge.Visible = true;
        }

        // Helper class for storing chart data
        private class SalesChartData
        {
            public List<decimal> Sales { get; set; } = new List<decimal>();
            public decimal MaxSales { get; set; }
        }

        #endregion

        #region Product Management Helper Methods

        private void LoadCategories()
        {
            if (cmbCategory == null) return;
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");
            var categories = dbService.GetAllCategories().OrderBy(c => c.Name).ToList();
            foreach (var category in categories)
            {
                cmbCategory.Items.Add(category.Name);
            }
        }

        private void LoadCategoryCombo()
        {
            if (cmbProductCategory == null) return;
            cmbProductCategory.Items.Clear();
            var categories = dbService.GetAllCategories().OrderBy(c => c.Name).ToList();
            foreach (var category in categories)
            {
                cmbProductCategory.Items.Add(category.Name);
            }
            if (cmbProductCategory.Items.Count > 0)
                cmbProductCategory.SelectedIndex = 0;
        }

        private void LoadIngredientCombo()
        {
            if (cmbIngredient == null) return;

            allIngredientsList = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();

            cmbIngredient.BeginUpdate();
            cmbIngredient.Items.Clear();
            foreach (var ingredient in allIngredientsList)
            {
                cmbIngredient.Items.Add(ingredient);
            }
            cmbIngredient.DisplayMember = "Name";
            cmbIngredient.ValueMember = "Id";
            cmbIngredient.Text = "";
            cmbIngredient.SelectedIndex = -1;  // Important: no selection
            cmbIngredient.EndUpdate();
        }

        private bool _isLoadingProducts = false;
        private void LoadProductCards()
        {
            if (flpProducts == null) return;

            // ▼▼▼ PREVENT RECURSIVE CALLS ▼▼▼
            if (_isLoadingProducts) return;
            _isLoadingProducts = true;
            // ▲▲▲ END OF FIX ▲▲▲

            try
            {
                flpProducts.SuspendLayout();
                flpProducts.Controls.Clear();

                var products = dbService.GetAllProducts().OrderBy(p => p.Name).ToList();

                string searchText = txtSearchProduct?.Text?.ToLower() ?? "";
                string? categoryFilter = cmbCategory?.SelectedItem?.ToString();

                foreach (var product in products.Where(p => p.IsActive))
                {
                    if (!string.IsNullOrEmpty(searchText) && !product.Name.ToLower().Contains(searchText))
                        continue;

                    if (categoryFilter != "All Categories" && categoryFilter != null && product.Category?.Name != categoryFilter)
                        continue;

                    Panel card = new Panel
                    {
                        Size = new Size(630, 170), // Increased height to fit the stock label
                        BackColor = DeepSeekSurface,
                        Margin = new Padding(0, 0, 0, 10),
                        Tag = product,
                        Padding = new Padding(10)
                    };

                    card.Paint += (s, e) =>
                    {
                        using (Pen pen = new Pen(DeepSeekBorder, 1))
                        {
                            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                        }
                        using (Pen accentPen = new Pen(DeepSeekAccent, 2))
                        {
                            e.Graphics.DrawLine(accentPen, 0, 0, card.Width, 0);
                        }
                    };

                    Label lblName = new Label
                    {
                        Text = product.Name,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        ForeColor = DeepSeekText,
                        Location = new Point(12, 12),
                        AutoSize = true
                    };

                    Label lblCategory = new Label
                    {
                        Text = $"Category: {product.Category?.Name ?? "Uncategorized"}",
                        Font = new Font("Segoe UI", 10, FontStyle.Regular),
                        ForeColor = DeepSeekTextMuted,
                        Location = new Point(12, 37),
                        AutoSize = true
                    };

                    // Calculate Stock
                    string? sizeToCheck = product.HasSizes ? "Small" : null;
                    int availableStock = GetMaxOrderableQuantity(product, sizeToCheck);
                    bool hasRecipe = product.ProductIngredients != null && product.ProductIngredients.Any();

                    string stockText = availableStock > 0 ? $"Available: {availableStock}" : (hasRecipe ? "Out of Stock" : "No Recipe");
                    Color stockColor = availableStock > 0 ? DeepSeekSuccess : (hasRecipe ? DeepSeekDanger : DeepSeekWarning);

                    Label lblStock = new Label
                    {
                        Text = stockText,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        ForeColor = stockColor,
                        Location = new Point(12, 57),
                        AutoSize = true
                    };
                    card.Controls.Add(lblStock);

                    int yOffset = 20; // Push the rest down

                    if (product.HasSizes)
                    {
                        Label lblSizes = new Label
                        {
                            Text = $"S: ₱{product.PriceSmall?.ToString("F2") ?? "0.00"}   M: ₱{product.PriceMedium?.ToString("F2") ?? "0.00"}   L: ₱{product.PriceLarge?.ToString("F2") ?? "0.00"}",
                            Font = new Font("Segoe UI", 10, FontStyle.Bold),
                            ForeColor = DeepSeekAccent,
                            Location = new Point(12, 80),
                            AutoSize = true
                        };
                        card.Controls.Add(lblSizes);
                        yOffset = 40;
                    }
                    else
                    {
                        Label lblPrice = new Label
                        {
                            Text = $"₱{product.Price:N2}",
                            Font = new Font("Segoe UI", 16, FontStyle.Bold),
                            ForeColor = DeepSeekSuccess,
                            Location = new Point(450, 15),
                            AutoSize = true
                        };
                        card.Controls.Add(lblPrice);
                    }

                    Button btnEdit = new Button
                    {
                        Text = "Edit",
                        Size = new Size(80, 32),
                        Location = new Point(12, 90 + yOffset),
                        BackColor = DeepSeekAccent,
                        ForeColor = DeepSeekText,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Tag = product,
                        FlatAppearance = { BorderSize = 0 }
                    };
                    btnEdit.Click += BtnEditProduct_Click!;

                    Button btnViewIngredients = new Button
                    {
                        Text = "Inventory",
                        Size = new Size(100, 32),
                        Location = new Point(100, 90 + yOffset),
                        BackColor = DeepSeekInfo,
                        ForeColor = DeepSeekText,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Tag = product,
                        FlatAppearance = { BorderSize = 0 }
                    };
                    btnViewIngredients.Click += BtnViewIngredients_Click!;

                    card.Controls.AddRange(new Control[] { lblName, lblCategory, btnEdit, btnViewIngredients });
                    flpProducts.Controls.Add(card);
                }
            }
            finally
            {
                // ▼▼▼ ALWAYS RELEASE THE GUARD ▼▼▼
                flpProducts.ResumeLayout();
                _isLoadingProducts = false;
                // ▲▲▲ END OF FIX ▲▲▲
            }
        }

        private decimal GetRequiredQtyPerUnit(ProductIngredient pi, bool hasSizes, string? size)
        {
            if (!hasSizes || string.IsNullOrWhiteSpace(size))
                return pi.Quantity;

            switch (size.Trim().ToLowerInvariant())
            {
                case "small":
                    return pi.QuantitySmall ?? pi.Quantity;
                case "medium":
                    return pi.QuantityMedium ?? pi.Quantity;
                case "large":
                    return pi.QuantityLarge ?? pi.Quantity;
                default:
                    return pi.Quantity;
            }
        }

        private int GetMaxOrderableQuantity(Product product, string? selectedSize = null)
        {
            try
            {
                var fullProduct = dbService.GetProductById(product.Id);
                if (fullProduct?.ProductIngredients == null || !fullProduct.ProductIngredients.Any())
                    return 0;

                var freshInventory = dbService.GetAllInventory()
                    .ToDictionary(i => i.IngredientId ?? 0, i => i.Quantity);

                int? maxQty = null;

                foreach (var pi in fullProduct.ProductIngredients)
                {
                    if (pi.IngredientId <= 0) continue;

                    if (!string.IsNullOrEmpty(pi.RequiredSize) && pi.RequiredSize != selectedSize)
                        continue;

                    decimal perUnit = GetRequiredQtyPerUnit(pi, product.HasSizes, selectedSize);
                    if (perUnit <= 0) return 0;

                    decimal available = freshInventory.TryGetValue(pi.IngredientId, out var q) ? q : 0;
                    int canMake = (int)Math.Floor(available / perUnit);
                    maxQty = maxQty.HasValue ? Math.Min(maxQty.Value, canMake) : canMake;

                    if (maxQty.Value <= 0) return 0;
                }

                return maxQty ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        private void TxtSearchProduct_TextChanged(object sender, EventArgs e) => LoadProductCards();

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadProductCards();

        private void BtnNewProduct_Click(object sender, EventArgs e)
        {
            if (pnlIngredientPanel != null) pnlIngredientPanel.Visible = false;
            selectedProductId = null;
            selectedProduct = null;
            ClearProductForm();
            if (pnlProductForm != null)
            {
                pnlProductForm.Visible = true;
                pnlProductForm.BringToFront();
                txtProductName?.Focus();
            }
        }

        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Product product)
            {
                if (pnlIngredientPanel != null) pnlIngredientPanel.Visible = false;
                selectedProductId = product.Id;
                selectedProduct = product;

                if (txtProductName != null) txtProductName.Text = product.Name;
                if (txtProductPrice != null) txtProductPrice.Text = product.Price.ToString("F2");
                if (cmbProductCategory != null && product.Category != null)
                    cmbProductCategory.SelectedItem = product.Category.Name;

                if (chkHasSizes != null)
                {
                    chkHasSizes.Checked = product.HasSizes;
                    if (pnlSizePricing != null) pnlSizePricing.Visible = product.HasSizes;
                }

                if (txtProductSmallPrice != null) txtProductSmallPrice.Text = product.PriceSmall?.ToString("F2") ?? "0.00";
                if (txtProductMediumPrice != null) txtProductMediumPrice.Text = product.PriceMedium?.ToString("F2") ?? "0.00";
                if (txtProductLargePrice != null) txtProductLargePrice.Text = product.PriceLarge?.ToString("F2") ?? "0.00";

                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    string imagePath = Path.Combine(Application.StartupPath, product.ImagePath);
                    if (File.Exists(imagePath))
                    {
                        try
                        {
                            picProductImage!.Image = Image.FromFile(imagePath);
                            selectedImagePath = product.ImagePath;
                        }
                        catch
                        {
                            picProductImage!.Image = null;
                            selectedImagePath = null;
                        }
                    }
                    else
                    {
                        picProductImage!.Image = null;
                        selectedImagePath = null;
                    }
                }
                else
                {
                    picProductImage!.Image = null;
                    selectedImagePath = null;
                }

                if (pnlProductForm != null)
                {
                    pnlProductForm.Visible = true;
                    pnlProductForm.BringToFront();
                }
            }
        }

        private void BtnViewIngredients_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Product product)
            {
                // 1. Hide the Add/Edit form, Show the Ingredient panel
                if (pnlProductForm != null) pnlProductForm.Visible = false;

                if (pnlIngredientPanel != null)
                {
                    pnlIngredientPanel.Visible = true;
                    pnlIngredientPanel.BringToFront();
                }

                // 2. Update the selected product globals
                selectedProductId = product.Id;
                selectedProduct = product;

                // 3. Update the Product Name label in the Ingredient panel
                var lblProductNameControl = pnlIngredientPanel?.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblProductName");
                if (lblProductNameControl != null)
                    lblProductNameControl.Text = $"Product: {product.Name}";

                // 4. Dynamically configure the input boxes (Small/Med/Large vs Single)
                var grpSetIngredient = pnlIngredientPanel?.Controls.OfType<GroupBox>().FirstOrDefault(g => g.Text.Contains("Set Ingredient"));
                if (grpSetIngredient != null)
                {
                    // Find all the labels we need to toggle
                    var lblSmall = grpSetIngredient.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblSmallQtyLabel");
                    var lblMedium = grpSetIngredient.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblMediumQtyLabel");
                    var lblLarge = grpSetIngredient.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblLargeQtyLabel");

                    if (product.HasSizes)
                    {
                        grpSetIngredient.Text = "Set Ingredient Quantities by Size";

                        // Show everything
                        if (lblSmall != null) { lblSmall.Text = "Small Qty:"; lblSmall.Visible = true; }
                        if (lblMedium != null) { lblMedium.Visible = true; }
                        if (lblLarge != null) { lblLarge.Visible = true; }

                        if (nudMediumQty != null) { nudMediumQty.Visible = true; nudMediumQty.Value = 0; }
                        if (nudLargeQty != null) { nudLargeQty.Visible = true; nudLargeQty.Value = 0; }
                    }
                    else
                    {
                        grpSetIngredient.Text = "Set Ingredient Quantity";

                        // Hide Medium and Large labels & inputs
                        if (lblSmall != null) { lblSmall.Text = "Quantity:"; }

                        if (lblMedium != null) { lblMedium.Visible = false; }
                        if (lblLarge != null) { lblLarge.Visible = false; }

                        if (nudMediumQty != null) { nudMediumQty.Visible = false; nudMediumQty.Value = 0; }
                        if (nudLargeQty != null) { nudLargeQty.Visible = false; nudLargeQty.Value = 0; }
                    }
                }

                // 5. Load the ingredients from the database
                var fullProduct = dbService.GetProductById(product.Id);
                if (fullProduct != null && fullProduct.ProductIngredients != null)
                {
                    currentProductIngredients = new List<ProductIngredient>();
                    foreach (var pi in fullProduct.ProductIngredients)
                    {
                        if (pi.Ingredient == null && pi.IngredientId > 0)
                            pi.Ingredient = dbService.GetIngredientById(pi.IngredientId);

                        currentProductIngredients.Add(new ProductIngredient
                        {
                            Id = pi.Id,
                            ProductId = pi.ProductId,
                            IngredientId = pi.IngredientId,
                            Quantity = pi.Quantity,
                            QuantitySmall = pi.QuantitySmall,
                            QuantityMedium = pi.QuantityMedium,
                            QuantityLarge = pi.QuantityLarge,
                            Ingredient = pi.Ingredient,
                            RequiredSize = pi.RequiredSize
                        });
                    }
                }
                else
                {
                    currentProductIngredients = new List<ProductIngredient>();
                }

                // 6. Refresh the grid
                RefreshIngredientsGrid();
                UpdateCostSummary();

                // 7. Reset inputs
                if (nudSmallQty != null) nudSmallQty.Value = 0;
            }
        }

        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Product product)
            {
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete '{product.Name}'?\n\nThis product will be marked as inactive.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        dbService.DeleteProduct(product.Id);
                        MessageBox.Show($"Product '{product.Name}' has been deactivated.", "Product Deactivated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProductCards();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ChkHasSizes_CheckedChanged(object sender, EventArgs e)
        {
            bool hasSizes = chkHasSizes?.Checked ?? false;

            if (pnlSizePricing != null) pnlSizePricing.Visible = hasSizes;

            // Enable/disable base price textbox
            if (txtProductPrice != null)
            {
                txtProductPrice.Enabled = !hasSizes;
                txtProductPrice.BackColor = hasSizes ? DeepSeekTextMuted : DeepSeekBg;
                txtProductPrice.ForeColor = hasSizes ? DeepSeekTextMuted : DeepSeekText;
                if (hasSizes)
                {
                    txtProductPrice.Text = "0.00";
                    txtProductPrice.PlaceholderText = "Not required with sizes";
                }
                else
                {
                    txtProductPrice.Text = "0.00";
                    txtProductPrice.PlaceholderText = "";
                }
            }
        }

        private void BtnSaveProduct_Click(object sender, EventArgs e)
        {
            if (txtProductName == null || cmbProductCategory == null) return;

            string productName = txtProductName.Text.Trim();

            if (string.IsNullOrWhiteSpace(productName))
            {
                MessageBox.Show("Product name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ▼▼▼ ADD THIS VALIDATION ▼▼▼
            var existingProduct = dbService.GetAllProducts()
                .FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

            if (existingProduct != null && existingProduct.Id != (selectedProductId ?? 0))
            {
                MessageBox.Show($"A product named '{productName}' already exists.\n\nPlease use a different name or edit the existing product.",
                    "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // ▲▲▲ END OF VALIDATION ▲▲▲

            var selectedCategoryName = cmbProductCategory.SelectedItem?.ToString();
            var category = dbService.GetAllCategories().FirstOrDefault(c => c.Name == selectedCategoryName);

            if (category == null)
            {
                MessageBox.Show("Please select a valid category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hasSizes = chkHasSizes?.Checked ?? false;
            decimal price = 0;

            // Only validate base price if product does NOT have sizes
            if (!hasSizes)
            {
                if (!decimal.TryParse(txtProductPrice?.Text, out price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid base price greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                // For products with sizes, use the Small price as the base price
                decimal smallPrice = 0;
                if (txtProductSmallPrice != null && decimal.TryParse(txtProductSmallPrice.Text, out smallPrice) && smallPrice > 0)
                {
                    price = smallPrice;
                }
                else
                {
                    // If Small price is not set, use Medium or Large
                    decimal mediumPrice = 0;
                    decimal largePrice = 0;
                    if (txtProductMediumPrice != null && decimal.TryParse(txtProductMediumPrice.Text, out mediumPrice) && mediumPrice > 0)
                    {
                        price = mediumPrice;
                    }
                    else if (txtProductLargePrice != null && decimal.TryParse(txtProductLargePrice.Text, out largePrice) && largePrice > 0)
                    {
                        price = largePrice;
                    }
                    else
                    {
                        MessageBox.Show("Please enter at least one valid size price (Small, Medium, or Large).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            try
            {
                // Categories that should have Cup sizes as default ingredients
                string[] cupSizeCategories = new string[] { "Signature Coffee", "Non-Coffee", "Matcha" };
                bool shouldAddCupSizes = cupSizeCategories.Contains(selectedCategoryName);

                if (selectedProductId.HasValue)
                {
                    var product = dbService.GetProductById(selectedProductId.Value);
                    if (product != null)
                    {
                        product.Name = txtProductName.Text;
                        product.Price = price;
                        product.CategoryId = category.Id;
                        product.HasSizes = hasSizes;

                        if (!string.IsNullOrEmpty(selectedImagePath))
                            product.ImagePath = selectedImagePath;

                        if (hasSizes)
                        {
                            if (txtProductSmallPrice != null && decimal.TryParse(txtProductSmallPrice.Text, out decimal small))
                                product.PriceSmall = small;
                            if (txtProductMediumPrice != null && decimal.TryParse(txtProductMediumPrice.Text, out decimal medium))
                                product.PriceMedium = medium;
                            if (txtProductLargePrice != null && decimal.TryParse(txtProductLargePrice.Text, out decimal large))
                                product.PriceLarge = large;
                        }
                        else
                        {
                            product.PriceSmall = null;
                            product.PriceMedium = null;
                            product.PriceLarge = null;
                        }

                        dbService.UpdateProduct(product);
                        MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var product = new Product
                    {
                        Name = txtProductName.Text,
                        Price = price,
                        CategoryId = category.Id,
                        IsActive = true,
                        HasSizes = hasSizes,
                        ImagePath = selectedImagePath
                    };

                    if (hasSizes)
                    {
                        if (txtProductSmallPrice != null && decimal.TryParse(txtProductSmallPrice.Text, out decimal small))
                            product.PriceSmall = small;
                        if (txtProductMediumPrice != null && decimal.TryParse(txtProductMediumPrice.Text, out decimal medium))
                            product.PriceMedium = medium;
                        if (txtProductLargePrice != null && decimal.TryParse(txtProductLargePrice.Text, out decimal large))
                            product.PriceLarge = large;
                    }

                    dbService.AddProduct(product);

                    // If product is in a category that needs Cup sizes, add them as default ingredients
                    if (shouldAddCupSizes)
                    {
                        AddDefaultCupSizes(product.Id);
                    }

                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadProductCards();
                pnlProductForm!.Visible = false;
                ClearProductForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Product Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog.FilterIndex = 1;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(openFileDialog.FileName);
                    string imagesFolder = Path.Combine(Application.StartupPath, "Images", "Products");

                    // Create directory if it doesn't exist
                    Directory.CreateDirectory(imagesFolder);

                    string targetPath = Path.Combine(imagesFolder, fileName);

                    // Handle duplicate filenames
                    int counter = 1;
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    string extension = Path.GetExtension(fileName);

                    while (File.Exists(targetPath))
                    {
                        targetPath = Path.Combine(imagesFolder, $"{fileNameWithoutExt}_{counter}{extension}");
                        counter++;
                    }

                    File.Copy(openFileDialog.FileName, targetPath, false);
                    selectedImagePath = $"Images/Products/{Path.GetFileName(targetPath)}";

                    try
                    {
                        picProductImage!.Image = Image.FromFile(targetPath);
                        picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch
                    {
                        picProductImage!.Image = null;
                        MessageBox.Show("Failed to load image. The file may be corrupted.", "Image Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }
        private void AddDefaultCupSizes(int productId)
        {
            try
            {
                // Get the Cup size ingredients (create them if they don't exist)
                var smallCup = dbService.GetIngredientByName("Small Cup");
                var mediumCup = dbService.GetIngredientByName("Medium Cup");
                var largeCup = dbService.GetIngredientByName("Large Cup");

                // Create them if they don't exist
                if (smallCup == null)
                {
                    smallCup = new Ingredient { Name = "Small Cup", Unit = "pcs", MinimumStock = 100, IsActive = true };
                    dbService.AddIngredient(smallCup);
                }
                if (mediumCup == null)
                {
                    mediumCup = new Ingredient { Name = "Medium Cup", Unit = "pcs", MinimumStock = 100, IsActive = true };
                    dbService.AddIngredient(mediumCup);
                }
                if (largeCup == null)
                {
                    largeCup = new Ingredient { Name = "Large Cup", Unit = "pcs", MinimumStock = 100, IsActive = true };
                    dbService.AddIngredient(largeCup);
                }

                var productIngredients = new List<ProductIngredient>();

                // Add Small Cup
                productIngredients.Add(new ProductIngredient
                {
                    ProductId = productId,
                    IngredientId = smallCup.Id,
                    Quantity = 0,
                    QuantitySmall = 1,
                    QuantityMedium = 0,
                    QuantityLarge = 0,
                    RequiredSize = "Small" // <-- ADDED THIS
                });

                // Add Medium Cup
                productIngredients.Add(new ProductIngredient
                {
                    ProductId = productId,
                    IngredientId = mediumCup.Id,
                    Quantity = 0,
                    QuantitySmall = 0,
                    QuantityMedium = 1,
                    QuantityLarge = 0,
                    RequiredSize = "Medium" // <-- ADDED THIS
                });

                // Add Large Cup
                productIngredients.Add(new ProductIngredient
                {
                    ProductId = productId,
                    IngredientId = largeCup.Id,
                    Quantity = 0,
                    QuantitySmall = 0,
                    QuantityMedium = 0,
                    QuantityLarge = 1,
                    RequiredSize = "Large" // <-- ADDED THIS
                });

                dbService.SaveProductIngredients(productId, productIngredients);
            }
            catch (Exception ex)
            {
                // Log error but don't interrupt the flow
                System.Diagnostics.Debug.WriteLine($"Error adding default cup sizes: {ex.Message}");
            }
        }

        private void ClearProductForm()
        {
            if (txtProductName != null) txtProductName.Text = "";
            if (txtProductPrice != null) txtProductPrice.Text = "";
            if (txtProductSmallPrice != null) txtProductSmallPrice.Text = "0.00";
            if (txtProductMediumPrice != null) txtProductMediumPrice.Text = "0.00";
            if (txtProductLargePrice != null) txtProductLargePrice.Text = "0.00";
            if (chkHasSizes != null) chkHasSizes.Checked = false;
            if (pnlSizePricing != null) pnlSizePricing.Visible = false;
            if (picProductImage != null) picProductImage.Image = null;
            if (cmbProductCategory != null && cmbProductCategory.Items.Count > 0)
                cmbProductCategory.SelectedIndex = 0;
            selectedProductId = null;
            selectedProduct = null;
            selectedImagePath = null;
        }

        #endregion

        #region Product Management

        private void CmbIngredient_TextChanged(object sender, EventArgs e)
        {
            if (cmbIngredient == null) return;

            string searchText = cmbIngredient.Text;

            // Temporarily remove the event handler to avoid recursion
            cmbIngredient.TextChanged -= CmbIngredient_TextChanged;

            // Filter the list
            var filteredIngredients = allIngredientsList
                .Where(i => string.IsNullOrEmpty(searchText) || i.Name.ToLower().Contains(searchText.ToLower()))
                .ToList();

            // Check if the items in the combobox actually match the filtered list to avoid unnecessary rebuilds
            bool needsRebuild = cmbIngredient.Items.Count != filteredIngredients.Count;
            if (!needsRebuild)
            {
                for (int i = 0; i < filteredIngredients.Count; i++)
                {
                    if (cmbIngredient.Items[i] is Ingredient item && item.Id != filteredIngredients[i].Id)
                    {
                        needsRebuild = true;
                        break;
                    }
                }
            }

            if (needsRebuild)
            {
                cmbIngredient.BeginUpdate();
                cmbIngredient.Items.Clear();
                foreach (var ingredient in filteredIngredients)
                {
                    cmbIngredient.Items.Add(ingredient);
                }
                cmbIngredient.EndUpdate();
            }

            // Restore the text
            cmbIngredient.Text = searchText;

            // Re-attach the event handler
            cmbIngredient.TextChanged += CmbIngredient_TextChanged;

            // Force cursor to the end and keep focus
            if (cmbIngredient.Focused)
            {
                cmbIngredient.SelectionStart = cmbIngredient.Text.Length;
                cmbIngredient.SelectionLength = 0;
            }

            // Show dropdown if there are matches
            if (filteredIngredients.Any() && cmbIngredient.Text.Length > 0)
            {
                cmbIngredient.DroppedDown = true;
                // Keep the cursor visible in the text box part of the combobox
                Cursor.Current = Cursors.IBeam;
            }
        }

        private void CmbIngredient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbIngredient?.SelectedItem is Ingredient selected)
            {
                // Find the unit display label in the panel
                var lblSelectedUnit = pnlIngredientPanel?.Controls
                    .OfType<Label>()
                    .FirstOrDefault(l => l.Name == "lblSelectedUnit");

                if (lblSelectedUnit != null)
                {
                    lblSelectedUnit.Text = selected.Unit ?? "g";
                }
            }
        }
        private void ShowProductManagement(Product? productToEdit = null)
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();
            currentProductIngredients = new List<ProductIngredient>();

            Label lblTitle = new Label
            {
                Text = "Menu Product",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            SplitContainer splitContainer = new SplitContainer
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100),
                SplitterDistance = (pnlContent.Width - 60) * 50 / 100,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = DeepSeekBorder,
                SplitterWidth = 2,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // ========== LEFT PANEL - PRODUCTS LIST (50%) ==========

            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = DeepSeekBg,
                Padding = new Padding(15)
            };

            // 1. Fill panel FIRST
            flpProducts = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = DeepSeekBg,
                Padding = new Padding(0, 10, 0, 0)
            };

            // 2. Header second
            Label lblProductsHeader = new Label
            {
                Text = "Products",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // 3. Toolbar third
            Panel pnlTopToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.Transparent
            };

            Label lblSearch = new Label
            {
                Text = "Search",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(0, 0),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            txtSearchProduct = new TextBox
            {
                Location = new Point(0, 30),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Search products...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchProduct.TextChanged += TxtSearchProduct_TextChanged!;

            Label lblFilter = new Label
            {
                Text = "Filter by Category",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(265, 0),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(265, 30),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };
            cmbCategory.Items.Add("All Categories");
            LoadCategories();
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged!;

            btnNewProduct = new Button
            {
                Text = "+ Add New Product",
                Location = new Point(465, 30),
                Size = new Size(180, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnNewProduct.Click += BtnNewProduct_Click!;

            pnlTopToolbar.Controls.AddRange(new Control[] { lblSearch, txtSearchProduct, lblFilter, cmbCategory, btnNewProduct });

            this.BeginInvoke(new Action(() =>
            {
                if (flpProducts != null && flpProducts.IsHandleCreated)
                {

                    LoadProductCards();
                }
            }));

            // 4. Add to pnlLeft in REVERSE docking order (Fill first, Top last)
            pnlLeft.Controls.Add(flpProducts);
            pnlLeft.Controls.Add(lblProductsHeader);
            pnlLeft.Controls.Add(pnlTopToolbar);

            splitContainer.Panel1.Controls.Add(pnlLeft);



            // ========== RIGHT PANEL - INGREDIENTS MANAGEMENT (50%) ==========
            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = DeepSeekBg,
                Padding = new Padding(15)
            };

            // ========== INGREDIENT PANEL ==========
            if (pnlIngredientPanel == null)
            {
                pnlIngredientPanel = new Panel();
            }
            else
            {
                pnlIngredientPanel.Controls.Clear();
            }

            pnlIngredientPanel.Location = new Point(15, 15);
            pnlIngredientPanel.Size = new Size(splitContainer.Panel2.Width - 30, splitContainer.Panel2.Height - 30);
            pnlIngredientPanel.BackColor = DeepSeekSurface;
            pnlIngredientPanel.BorderStyle = BorderStyle.FixedSingle;
            pnlIngredientPanel.AutoScroll = true;
            pnlIngredientPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            bool isEditingProduct = productToEdit != null;
            pnlIngredientPanel.Visible = isEditingProduct;

            // Title
            Label lblIngredientTitle = new Label
            {
                Text = "Manage Ingredients",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Product name display
            Label lblProductNameLabel = new Label
            {
                Text = isEditingProduct ? $"Product: {productToEdit!.Name}" : "Product: ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekAccent,
                Location = new Point(15, 50),
                AutoSize = true,
                Name = "lblProductName"
            };

            dgvProductIngredients = new DataGridView
            {
                Location = new Point(15, 90),
                Width = 800,  // Fixed width instead of auto-stretching
                Height = 300,
                BackgroundColor = DeepSeekBg,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 10),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                GridColor = DeepSeekBorder,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            dgvProductIngredients.EnableHeadersVisualStyles = false;
            dgvProductIngredients.ColumnHeadersDefaultCellStyle.BackColor = DeepSeekSidebar;
            dgvProductIngredients.ColumnHeadersDefaultCellStyle.ForeColor = DeepSeekText;
            dgvProductIngredients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProductIngredients.ColumnHeadersHeight = 40;
            dgvProductIngredients.RowsDefaultCellStyle.BackColor = DeepSeekSurface;
            dgvProductIngredients.RowsDefaultCellStyle.ForeColor = DeepSeekText;
            dgvProductIngredients.RowsDefaultCellStyle.SelectionBackColor = DeepSeekHover;
            dgvProductIngredients.AlternatingRowsDefaultCellStyle.BackColor = DeepSeekBg;

            // Add columns
            dgvProductIngredients.Columns.Clear();
            dgvProductIngredients.Columns.Add("Ingredient", "Ingredient");
            dgvProductIngredients.Columns.Add("Unit", "Unit");
            dgvProductIngredients.Columns.Add("QuantitySmall", "Small Qty");
            dgvProductIngredients.Columns.Add("QuantityMedium", "Medium Qty");
            dgvProductIngredients.Columns.Add("QuantityLarge", "Large Qty");

            // SET EXPLICIT WIDTHS IN PIXELS
            dgvProductIngredients.Columns["Ingredient"].Width = 250;    // Make Ingredient column wider
            dgvProductIngredients.Columns["Unit"].Width = 100;
            dgvProductIngredients.Columns["QuantitySmall"].Width = 120;
            dgvProductIngredients.Columns["QuantityMedium"].Width = 120;
            dgvProductIngredients.Columns["QuantityLarge"].Width = 120;
            dgvProductIngredients.CellClick += DgvProductIngredients_CellClick!;
            // GroupBox for adding ingredients
            GroupBox grpSetIngredient = new GroupBox
            {
                Text = "Set Ingredient Quantity",
                Location = new Point(15, 410),
                Width = 550,
                Height = 150,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekText,
                BackColor = Color.Transparent
            };

            // Row 1: Ingredient selection
            Label lblIngredient = new Label { Text = "Ingredient:", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            cmbIngredient = new ComboBox
            {
                Location = new Point(100, 27),
                Width = 220,
                Height = 30,
                DropDownStyle = ComboBoxStyle.DropDown,
                Font = new Font("Segoe UI", 10),
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText
            };
            cmbIngredient.TextChanged += CmbIngredient_TextChanged;
            cmbIngredient.SelectedIndexChanged += CmbIngredient_SelectedIndexChanged;
            LoadIngredientCombo();

            Label lblUnitDisplay = new Label { Text = "Unit:", Location = new Point(340, 30), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            Label lblSelectedUnit = new Label { Text = "g", Location = new Point(380, 30), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DeepSeekAccent, Name = "lblSelectedUnit" };

            cmbIngredient.SelectedIndexChanged += (s, ev) =>
            {
                if (cmbIngredient.SelectedItem is Ingredient ing)
                {
                    lblSelectedUnit.Text = ing.Unit ?? "g";
                }
            };

            // ALWAYS CREATE ALL 3 INPUTS
            Label lblSmallQty = new Label { Text = "Small Qty:", Location = new Point(15, 70), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted, Name = "lblSmallQtyLabel" };
            nudSmallQty = new NumericUpDown { Location = new Point(100, 67), Width = 100, Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Value = 0, BackColor = DeepSeekSurface, ForeColor = DeepSeekText };

            Label lblMediumQty = new Label { Text = "Medium Qty:", Location = new Point(220, 70), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted, Name = "lblMediumQtyLabel" };
            nudMediumQty = new NumericUpDown { Location = new Point(310, 67), Width = 100, Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Value = 0, BackColor = DeepSeekSurface, ForeColor = DeepSeekText };

            Label lblLargeQty = new Label { Text = "Large Qty:", Location = new Point(430, 70), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted, Name = "lblLargeQtyLabel" };
            nudLargeQty = new NumericUpDown { Location = new Point(520, 67), Width = 100, Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Value = 0, BackColor = DeepSeekSurface, ForeColor = DeepSeekText };
            

            grpSetIngredient.Controls.AddRange(new Control[] {
                lblIngredient, cmbIngredient, lblUnitDisplay, lblSelectedUnit,
                lblSmallQty, nudSmallQty, lblMediumQty, nudMediumQty, lblLargeQty, nudLargeQty
            });

            // Buttons (Common for both)
            btnSetIngredient = new Button { Text = "Set", Location = new Point(15, 110), Width = 80, Height = 30, BackColor = DeepSeekAccent, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnSetIngredient.Click += BtnSetIngredient_Click!;

            btnRemoveIngredient = new Button { Text = "Remove", Location = new Point(105, 110), Width = 80, Height = 30, BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnRemoveIngredient.Click += BtnRemoveIngredient_Click!;

            btnClearIngredients = new Button { Text = "Clear All", Location = new Point(195, 110), Width = 80, Height = 30, BackColor = DeepSeekWarning, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnClearIngredients.Click += BtnClearIngredients_Click!;

            grpSetIngredient.Controls.AddRange(new Control[] { btnSetIngredient, btnRemoveIngredient, btnClearIngredients });

            // Save and Cancel buttons
            btnSaveIngredients = new Button
            {
                Text = "Save Ingredients",
                Location = new Point(15, 580),
                Width = 140,
                Height = 40,
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnSaveIngredients.Click += BtnSaveIngredients_Click!;

            btnCancelIngredients = new Button
            {
                Text = "Close",
                Location = new Point(170, 580),
                Width = 100,
                Height = 40,
                BackColor = DeepSeekTextMuted,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancelIngredients.Click += (s, e) => { pnlIngredientPanel.Visible = false; ClearIngredientSelection(); };

            // Add all controls to panel
            pnlIngredientPanel.Controls.Add(lblIngredientTitle);
            pnlIngredientPanel.Controls.Add(lblProductNameLabel);
            pnlIngredientPanel.Controls.Add(dgvProductIngredients);
            pnlIngredientPanel.Controls.Add(grpSetIngredient);
            pnlIngredientPanel.Controls.Add(btnSaveIngredients);
            pnlIngredientPanel.Controls.Add(btnCancelIngredients);

            // ========== PRODUCT FORM PANEL ==========
            if (pnlProductForm == null)
            {
                pnlProductForm = new Panel();
            }
            else
            {
                pnlProductForm.Controls.Clear();
            }

            pnlProductForm.Location = new Point(15, 15);
            pnlProductForm.Size = new Size(splitContainer.Panel2.Width - 30, splitContainer.Panel2.Height - 30);
            pnlProductForm.BackColor = DeepSeekSurface;
            pnlProductForm.BorderStyle = BorderStyle.FixedSingle;
            pnlProductForm.Visible = false;
            pnlProductForm.AutoScroll = true;
            pnlProductForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            Label lblProductFormTitle = new Label
            {
                Text = "Product Details",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Product Name
            Label lblProdName = new Label
            {
                Text = "Product Name:",
                Location = new Point(15, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            txtProductName = new TextBox
            {
                Location = new Point(140, 57),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Category
            Label lblProdCategory = new Label
            {
                Text = "Category:",
                Location = new Point(15, 110),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            cmbProductCategory = new ComboBox
            {
                Location = new Point(140, 107),
                Size = new Size(200, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText
            };
            LoadCategoryCombo();

            chkHasSizes = new CheckBox
            {
                Text = "This product has size variants (Small, Medium, Large)",
                Location = new Point(15, 160),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Checked = false
            };
            chkHasSizes.CheckedChanged += (s, e) =>
            {
                bool hasSizes = chkHasSizes.Checked;

                // Show/hide size pricing panel
                if (pnlSizePricing != null) pnlSizePricing.Visible = hasSizes;

                // Enable/disable base price textbox
                if (txtProductPrice != null)
                {
                    txtProductPrice.Enabled = !hasSizes;
                    txtProductPrice.BackColor = hasSizes ? DeepSeekTextMuted : DeepSeekBg;
                    txtProductPrice.ForeColor = hasSizes ? DeepSeekTextMuted : DeepSeekText;
                    txtProductPrice.Text = hasSizes ? "0.00" : "0.00";
                }

                // Add a visual indicator
                if (hasSizes)
                {
                    // Optional: Add a tooltip or label to inform user
                    // You can also change the label color
                }
            };

            // Size Pricing Panel
            pnlSizePricing = new Panel
            {
                Location = new Point(15, 195),
                Size = new Size(550, 80),
                BackColor = DeepSeekBg,
                Visible = false
            };

            Label lblSmallPrice = new Label { Text = "Small Price:", Location = new Point(15, 15), AutoSize = true, ForeColor = DeepSeekTextMuted };
            txtProductSmallPrice = new TextBox { Location = new Point(110, 12), Size = new Size(100, 30), Text = "0.00", BackColor = DeepSeekSurface, ForeColor = DeepSeekText };

            Label lblMediumPrice = new Label { Text = "Medium Price:", Location = new Point(230, 15), AutoSize = true, ForeColor = DeepSeekTextMuted };
            txtProductMediumPrice = new TextBox { Location = new Point(340, 12), Size = new Size(100, 30), Text = "0.00", BackColor = DeepSeekSurface, ForeColor = DeepSeekText };

            Label lblLargePrice = new Label { Text = "Large Price:", Location = new Point(15, 50), AutoSize = true, ForeColor = DeepSeekTextMuted };
            txtProductLargePrice = new TextBox { Location = new Point(110, 47), Size = new Size(100, 30), Text = "0.00", BackColor = DeepSeekSurface, ForeColor = DeepSeekText };

            lblBasePriceNote = new Label
            {
                Text = "Base price will be used for products without sizes",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(230, 50),
                AutoSize = true
            };

            pnlSizePricing.Controls.AddRange(new Control[] {
        lblSmallPrice, txtProductSmallPrice,
        lblMediumPrice, txtProductMediumPrice,
        lblLargePrice, txtProductLargePrice,
        lblBasePriceNote
    });

            // Base Price
            Label lblProdPrice = new Label
            {
                Text = "Base Price:",
                Location = new Point(15, 290),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            txtProductPrice = new TextBox
            {
                Location = new Point(140, 287),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Text = "0.00"
            };

            // Product Image
            Label lblImage = new Label
            {
                Text = "Product Image:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(15, 340),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            picProductImage = new PictureBox
            {
                Location = new Point(140, 330),
                Size = new Size(80, 80),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            btnSelectImage = new Button
            {
                Text = "Browse...",
                Location = new Point(230, 355),
                Size = new Size(80, 30),
                BackColor = DeepSeekAccent,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnSelectImage.Click += BtnSelectImage_Click!;

            // Buttons
            btnSaveProduct = new Button
            {
                Text = "SAVE PRODUCT",
                Location = new Point(140, 430),
                Size = new Size(150, 45),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnSaveProduct.Click += BtnSaveProduct_Click!;

            btnCancelProduct = new Button
            {
                Text = "Cancel",
                Location = new Point(310, 430),
                Size = new Size(120, 45),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancelProduct.Click += (s, e) =>
            {
                pnlProductForm.Visible = false;
                ClearProductForm();
            };

            pnlProductForm.Controls.AddRange(new Control[] {
        lblProductFormTitle,
        lblProdName, txtProductName,
        lblProdCategory, cmbProductCategory,
        chkHasSizes, pnlSizePricing,
        lblProdPrice, txtProductPrice,
        lblImage, picProductImage, btnSelectImage,
        btnSaveProduct, btnCancelProduct
    });

            pnlRight.Controls.Add(pnlProductForm);
            pnlRight.Controls.Add(pnlIngredientPanel);

            splitContainer.Panel1.Controls.Add(pnlLeft);
            splitContainer.Panel2.Controls.Add(pnlRight);

            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(splitContainer);

            // ... (At the very end of ShowProductManagement, before the Resize event) ...

            if (isEditingProduct)
            {
                var fullProduct = dbService.GetProductById(productToEdit!.Id);
                if (fullProduct != null && fullProduct.ProductIngredients != null)
                {
                    currentProductIngredients = new List<ProductIngredient>();
                    foreach (var pi in fullProduct.ProductIngredients)
                    {
                        if (pi.Ingredient == null && pi.IngredientId > 0)
                            pi.Ingredient = dbService.GetIngredientById(pi.IngredientId);

                        currentProductIngredients.Add(new ProductIngredient
                        {
                            Id = pi.Id,
                            ProductId = pi.ProductId,
                            IngredientId = pi.IngredientId,
                            Quantity = pi.Quantity,
                            QuantitySmall = pi.QuantitySmall,
                            QuantityMedium = pi.QuantityMedium,
                            QuantityLarge = pi.QuantityLarge,
                            Ingredient = pi.Ingredient
                        });
                    }
                }

                if (pnlIngredientPanel != null) pnlIngredientPanel.BringToFront();
                RefreshIngredientsGrid();
            }

            // Setup auto-refresh timer for product availability
            if (productRefreshTimer != null)
            {
                productRefreshTimer.Stop();
                productRefreshTimer.Dispose();
            }

            productRefreshTimer = new System.Windows.Forms.Timer { Interval = 10000 }; // 10 seconds
            productRefreshTimer.Tick += (s, e) =>
            {
                if (_isLoadingProducts) return;
                if (flpProducts != null && flpProducts.Visible)
                {
                    LoadProductCards();
                }
            };
            productRefreshTimer.Start();

            pnlContent.Resize += (s, e) =>
            {
                // Ensure we have valid dimensions before setting
                int newWidth = pnlContent.Width - 60;
                int newHeight = pnlContent.Height - 100;

                if (newWidth > 0 && newHeight > 0)
                {
                    splitContainer.Size = new Size(newWidth, newHeight);

                    int splitterDist = newWidth * 50 / 100;
                    if (splitterDist > 0 && splitterDist < splitContainer.Width)
                    {
                        splitContainer.SplitterDistance = splitterDist;
                    }
                }

                if (flpProducts != null && splitContainer.Panel1.Width > 0)
                {
                    flpProducts.Size = new Size(splitContainer.Panel1.Width - 30, splitContainer.Panel1.Height - 120);
                }

                if (pnlIngredientPanel != null && splitContainer.Panel2.Width > 0)
                {
                    pnlIngredientPanel.Size = new Size(splitContainer.Panel2.Width - 30, splitContainer.Panel2.Height - 30);

                    if (dgvProductIngredients != null && pnlIngredientPanel.Width > 0)
                    {
                        dgvProductIngredients.Width = pnlIngredientPanel.Width - 30;
                    }

                    if (grpSetIngredient != null && pnlIngredientPanel.Width > 0)
                    {
                        grpSetIngredient.Width = pnlIngredientPanel.Width - 30;
                    }
                }

                if (pnlProductForm != null && splitContainer.Panel2.Width > 0)
                {
                    pnlProductForm.Size = new Size(splitContainer.Panel2.Width - 30, splitContainer.Panel2.Height - 30);
                }
            };
        }

        #endregion

            #region PDF Export

        private void SetupPDFExportButtons()
        {
            // Add PDF export buttons to Sales Report tab
            if (pnlDateRange != null && btnGenerateReport != null)
            {
                btnExportSalesPDF = new Button
                {
                    Text = "📄 Export PDF",
                    Location = new Point(btnGenerateReport.Location.X + btnGenerateReport.Width + 10, btnGenerateReport.Location.Y),
                    Size = new Size(130, 35),
                    BackColor = DeepSeekDanger,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    FlatAppearance = { BorderSize = 0 }
                };
                btnExportSalesPDF.Click += BtnExportSalesPDF_Click!;
                pnlDateRange.Controls.Add(btnExportSalesPDF);
            }
        }

        private async void BtnExportSalesPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpReportStart == null || dtpReportEnd == null)
                {
                    MessageBox.Show("Please select a date range first.", "No Date Range",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Cursor = Cursors.WaitCursor;
                btnExportSalesPDF!.Enabled = false;
                btnExportSalesPDF.Text = "Generating...";

                DateTime startDate = dtpReportStart.Value.Date;
                DateTime endDate = dtpReportEnd.Value.Date.AddDays(1).AddSeconds(-1);

                // Gather data
                var allTransactions = dbService.GetAllTransactions();
                var transactions = allTransactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate
                             && (t.Status == "Completed" || t.Status == "Fulfilled"))
                    .ToList();

                decimal totalSales = transactions.Sum(t => t.Total);
                int totalItemsSold = transactions.Sum(t => t.TransactionItems?.Sum(ti => ti.Quantity) ?? 0);
                int totalTransactions = transactions.Count;

                // Build product performance data
                var productPerformanceDict = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();
                foreach (var transaction in transactions)
                {
                    if (transaction.TransactionItems != null)
                    {
                        foreach (var item in transaction.TransactionItems)
                        {
                            string productName = item.Product?.Name ?? "Unknown Product";
                            if (productPerformanceDict.ContainsKey(item.ProductId))
                            {
                                var existing = productPerformanceDict[item.ProductId];
                                productPerformanceDict[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                            }
                            else
                            {
                                productPerformanceDict[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                            }
                        }
                    }
                }

                decimal totalRevenue = productPerformanceDict.Sum(p => p.Value.Revenue);
                var productPerformanceList = new List<SalesProductPerformance>();
                foreach (var p in productPerformanceDict.OrderByDescending(x => x.Value.Revenue))
                {
                    decimal percentOfSales = totalRevenue > 0 ? (p.Value.Revenue / totalRevenue) * 100 : 0;
                    string performance = percentOfSales >= 20 ? "Best Seller" : percentOfSales >= 10 ? "Good Seller" : "Slow Mover";

                    productPerformanceList.Add(new SalesProductPerformance
                    {
                        ProductName = p.Value.Name,
                        UnitsSold = p.Value.Quantity,
                        Revenue = p.Value.Revenue,
                        PercentOfSales = percentOfSales,
                        PerformanceRating = performance
                    });
                }

                // Build chart data
                var chartData = new List<SalesChartDataPoint>();
                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    decimal dailySales = transactions.Where(t => t.TransactionDate.Date == date.Date).Sum(t => t.Total);
                    chartData.Add(new SalesChartDataPoint { Date = date, Sales = dailySales });
                }

                // Generate PDF
                var pdfService = new PDFExportService();
                byte[] pdfBytes = pdfService.GenerateSalesReportPDF(
                    startDate, endDate, totalSales, totalItemsSold, totalTransactions,
                    productPerformanceList, chartData);

                // Save file dialog
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF Files|*.pdf";
                    saveDialog.FileName = $"Sales_Report_{startDate:yyyyMMdd}_to_{endDate:yyyyMMdd}.pdf";
                    saveDialog.Title = "Save Sales Report";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        await File.WriteAllBytesAsync(saveDialog.FileName, pdfBytes);
                        MessageBox.Show($"Sales report saved successfully!\n\nLocation: {saveDialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Ask if user wants to open the file
                        DialogResult openResult = MessageBox.Show("Would you like to open the PDF file?", "Open File",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (openResult == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnExportSalesPDF != null)
                {
                    btnExportSalesPDF.Enabled = true;
                    btnExportSalesPDF.Text = "📄 Export PDF";
                }
            }
        }

        private void BtnPreviewSalesPDF_Click(object sender, EventArgs e)
        {
            if (dtpReportStart == null || dtpReportEnd == null)
            {
                MessageBox.Show("Please select a date range first.", "No Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime startDate = dtpReportStart.Value.Date;
            DateTime endDate = dtpReportEnd.Value.Date.AddDays(1).AddSeconds(-1);

            // Gather data (same logic as your Export method)
            var allTransactions = dbService.GetAllTransactions();
            var transactions = allTransactions
                .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate && t.Status == "Completed")
                .ToList();

            decimal totalSales = transactions.Sum(t => t.Total);
            int totalItemsSold = transactions.Sum(t => t.TransactionItems?.Sum(ti => ti.Quantity) ?? 0);
            int totalTransactions = transactions.Count;

            // Build product performance
            var productPerformanceDict = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();
            foreach (var transaction in transactions)
            {
                if (transaction.TransactionItems != null)
                {
                    foreach (var item in transaction.TransactionItems)
                    {
                        string productName = item.Product?.Name ?? "Unknown Product";
                        if (productPerformanceDict.ContainsKey(item.ProductId))
                        {
                            var existing = productPerformanceDict[item.ProductId];
                            productPerformanceDict[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                        }
                        else
                        {
                            productPerformanceDict[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                        }
                    }
                }
            }

            decimal totalRevenue = productPerformanceDict.Sum(p => p.Value.Revenue);
            var productPerformanceList = new List<SalesProductPerformance>();
            foreach (var p in productPerformanceDict.OrderByDescending(x => x.Value.Revenue))
            {
                decimal percentOfSales = totalRevenue > 0 ? (p.Value.Revenue / totalRevenue) * 100 : 0;
                string performance = percentOfSales >= 20 ? "Best Seller" : percentOfSales >= 10 ? "Good Seller" : "Slow Mover";

                productPerformanceList.Add(new SalesProductPerformance
                {
                    ProductName = p.Value.Name,
                    UnitsSold = p.Value.Quantity,
                    Revenue = p.Value.Revenue,
                    PercentOfSales = percentOfSales,
                    PerformanceRating = performance
                });
            }

            // Open the Preview Form
            using (var previewForm = new ReportPreviewForm(
                startDate,
                endDate,
                totalSales,
                totalItemsSold,
                totalTransactions,
                productPerformanceList,
                new List<SalesChartDataPoint>(),
                () => BtnExportSalesPDF_Click(null, EventArgs.Empty)
            ))
            {
                previewForm.ShowDialog();
            }
        }

        private async void BtnExportInventoryPDF_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnExportInventoryPDF!.Enabled = false;
                btnExportInventoryPDF.Text = "Generating...";

                // Gather inventory data
                var ingredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();
                var inventory = dbService.GetAllInventory();

                int totalIngredients = ingredients.Count;
                int lowStockCount = 0;
                int outOfStockCount = 0;

                var inventoryItems = new List<InventoryItemReport>();

                foreach (var ingredient in ingredients)
                {
                    var stock = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                    decimal currentStock = stock?.Quantity ?? 0;

                    string status = currentStock <= 0 ? "Out of Stock" :
                                   currentStock < ingredient.MinimumStock ? "Low Stock" : "In Stock";

                    if (status == "Low Stock") lowStockCount++;
                    if (status == "Out of Stock") outOfStockCount++;

                    inventoryItems.Add(new InventoryItemReport
                    {
                        IngredientName = ingredient.Name,
                        CurrentStock = currentStock,
                        Unit = ingredient.Unit ?? "g",
                        MinimumStock = ingredient.MinimumStock,
                        Status = status
                    });
                }

                // Generate PDF
                var pdfService = new PDFExportService();
                byte[] pdfBytes = pdfService.GenerateInventoryReportPDF(
                    inventoryItems, totalIngredients, lowStockCount, outOfStockCount);

                // Save file dialog
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF Files|*.pdf";
                    saveDialog.FileName = $"Inventory_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    saveDialog.Title = "Save Inventory Report";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        await File.WriteAllBytesAsync(saveDialog.FileName, pdfBytes);
                        MessageBox.Show($"Inventory report saved successfully!\n\nLocation: {saveDialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Ask if user wants to open the file
                        DialogResult openResult = MessageBox.Show("Would you like to open the PDF file?", "Open File",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (openResult == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnExportInventoryPDF != null)
                {
                    btnExportInventoryPDF.Enabled = true;
                    btnExportInventoryPDF.Text = "📄 Export PDF";
                }
            }
        }

        #endregion

        #region Quick Report Actions

        // Sales Report Quick Actions
        private void BtnDailySalesReport_Click(object sender, EventArgs e)
        {
            if (dtpReportStart == null || dtpReportEnd == null) return;

            // Set to today's date
            dtpReportStart.Value = DateTime.Today;
            dtpReportEnd.Value = DateTime.Today;

            // Generate the report
            LoadSalesReport();

            // Refresh the chart
            if (pnlSalesChart != null)
            {
                pnlSalesChart.Invalidate();
            }

            MessageBox.Show($"Showing sales report for {DateTime.Today:MMMM dd, yyyy}",
                "Daily Sales Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnMonthlySalesReport_Click(object sender, EventArgs e)
        {
            if (dtpReportStart == null || dtpReportEnd == null) return;

            // Show month selection dialog
            using (Form monthDialog = CreateMonthSelectionDialog())
            {
                if (monthDialog.ShowDialog() == DialogResult.OK)
                {
                    DateTime selectedMonth = (DateTime)monthDialog.Tag;
                    DateTime startOfMonth = new DateTime(selectedMonth.Year, selectedMonth.Month, 1);
                    DateTime endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                    dtpReportStart.Value = startOfMonth;
                    dtpReportEnd.Value = endOfMonth;

                    // Generate the report
                    LoadSalesReport();

                    // Refresh the chart
                    if (pnlSalesChart != null)
                    {
                        pnlSalesChart.Invalidate();
                    }

                    MessageBox.Show($"Showing sales report for {startOfMonth:MMMM yyyy}",
                        "Monthly Sales Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Inventory Report Quick Actions
        private void BtnDailyInventoryReport_Click(object sender, EventArgs e)
        {
            // For inventory, "today's inventory" just shows current inventory
            // with a note about the date
            LoadInventoryReport();

            // Add a timestamp label to indicate this is current inventory
            if (pnlInventoryContainer != null)
            {
                // Find or create timestamp label
                Label? timestampLabel = pnlInventoryContainer.Controls.OfType<Label>()
                    .FirstOrDefault(l => l.Name == "lblInventoryTimestamp");

                if (timestampLabel == null)
                {
                    timestampLabel = new Label
                    {
                        Name = "lblInventoryTimestamp",
                        Font = new Font("Segoe UI", 9, FontStyle.Italic),
                        ForeColor = DeepSeekTextMuted,
                        Location = new Point(15, pnlInventoryContainer.Height - 25),
                        AutoSize = true,
                        Anchor = AnchorStyles.Bottom | AnchorStyles.Left
                    };
                    pnlInventoryContainer.Controls.Add(timestampLabel);
                }

                timestampLabel.Text = $"Inventory as of {DateTime.Now:MMMM dd, yyyy HH:mm:ss}";
                timestampLabel.BringToFront();
            }

            MessageBox.Show($"Showing current inventory status as of {DateTime.Now:MMMM dd, yyyy HH:mm:ss}",
                "Daily Inventory Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnMonthlyInventoryReport_Click(object sender, EventArgs e)
        {
            // Show month selection dialog for inventory snapshot
            using (Form monthDialog = CreateMonthSelectionDialog())
            {
                if (monthDialog.ShowDialog() == DialogResult.OK)
                {
                    DateTime selectedMonth = (DateTime)monthDialog.Tag;

                    // For monthly inventory, we show a historical snapshot
                    // You can implement this to show inventory levels at the end of that month
                    // For now, we'll show current inventory with a note
                    LoadInventoryReport();

                    // Add a timestamp label indicating this is a snapshot
                    if (pnlInventoryContainer != null)
                    {
                        Label? timestampLabel = pnlInventoryContainer.Controls.OfType<Label>()
                            .FirstOrDefault(l => l.Name == "lblInventoryTimestamp");

                        if (timestampLabel == null)
                        {
                            timestampLabel = new Label
                            {
                                Name = "lblInventoryTimestamp",
                                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                                ForeColor = DeepSeekTextMuted,
                                Location = new Point(15, pnlInventoryContainer.Height - 25),
                                AutoSize = true,
                                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
                            };
                            pnlInventoryContainer.Controls.Add(timestampLabel);
                        }

                        timestampLabel.Text = $"Inventory snapshot for {selectedMonth:MMMM yyyy} (as of current data)";
                        timestampLabel.BringToFront();
                    }

                    MessageBox.Show($"Showing inventory report for {selectedMonth:MMMM yyyy}",
                        "Monthly Inventory Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Helper method to create month selection dialog
        private Form CreateMonthSelectionDialog()
        {
            Form dialog = new Form
            {
                Text = "Select Month",
                Size = new Size(300, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = DeepSeekSurface
            };

            // Month selection using MonthCalendar
            MonthCalendar monthCalendar = new MonthCalendar
            {
                Location = new Point(20, 20),
                Size = new Size(240, 160),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                TitleBackColor = DeepSeekAccent,
                TitleForeColor = DeepSeekText
            };

            // Show only one month at a time and remove week numbers
            monthCalendar.CalendarDimensions = new Size(1, 1);
            monthCalendar.ShowWeekNumbers = false;

            // Set to current month
            monthCalendar.SetDate(DateTime.Now);

            Button btnOK = new Button
            {
                Text = "OK",
                Location = new Point(60, 130),
                Size = new Size(80, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(150, 130),
                Size = new Size(80, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.Add(monthCalendar);
            dialog.Controls.Add(btnOK);
            dialog.Controls.Add(btnCancel);

            dialog.Tag = monthCalendar.SelectionStart;

            monthCalendar.DateSelected += (s, ev) =>
            {
                dialog.Tag = ev.Start;
            };

            return dialog;
        }

        // Add this method to handle date range validation for monthly reports
        private void DtpReportStart_ValueChanged(object sender, EventArgs e)
        {
            if (dtpReportStart != null && dtpReportEnd != null)
            {
                // Optional: Add validation to prevent selecting dates beyond end date
                if (dtpReportStart.Value > dtpReportEnd.Value)
                {
                    dtpReportEnd.Value = dtpReportStart.Value;
                }
            }
        }

        private void DtpReportEnd_ValueChanged(object sender, EventArgs e)
        {
            if (dtpReportStart != null && dtpReportEnd != null)
            {
                // Optional: Add validation to prevent selecting dates before start date
                if (dtpReportEnd.Value < dtpReportStart.Value)
                {
                    dtpReportStart.Value = dtpReportEnd.Value;
                }
            }
        }

        #endregion

        #region Month Selection Helper

        private (DateTime startDate, DateTime endDate)? ShowMonthSelector(string title)
        {
            Form dialog = new Form
            {
                Text = title,
                Size = new Size(420, 270),  // Increased width further
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = DeepSeekSurface
            };

            // Year selection
            Label lblYear = new Label
            {
                Text = "Select Year:",
                Location = new Point(25, 25),
                Size = new Size(90, 25),  // Increased width
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            NumericUpDown nudYear = new NumericUpDown
            {
                Location = new Point(125, 22),  // Moved right
                Size = new Size(110, 28),
                Minimum = 2020,
                Maximum = DateTime.Now.Year + 5,
                Value = DateTime.Now.Year,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 11)
            };

            // Month selection - with better spacing
            Label lblMonth = new Label
            {
                Text = "Select Month:",
                Location = new Point(25, 65),
                Size = new Size(90, 25),  // Increased width
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            ComboBox cmbMonth = new ComboBox
            {
                Location = new Point(125, 62),  // Moved right to align with year dropdown
                Size = new Size(180, 28),  // Increased width for full month names
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 11)
            };

            string[] months = { "January", "February", "March", "April", "May", "June",
                        "July", "August", "September", "October", "November", "December" };
            cmbMonth.Items.AddRange(months);
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            // Preview panel with date range
            Panel pnlPreview = new Panel
            {
                Location = new Point(25, 110),
                Size = new Size(360, 55),
                BackColor = DeepSeekBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPreviewTitle = new Label
            {
                Text = "Date Range:",
                Location = new Point(10, 8),
                Size = new Size(80, 20),
                ForeColor = DeepSeekTextMuted,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Label lblPreview = new Label
            {
                Location = new Point(10, 30),
                Size = new Size(340, 20),
                ForeColor = DeepSeekAccent,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlPreview.Controls.AddRange(new Control[] { lblPreviewTitle, lblPreview });

            // Update preview when selection changes
            void UpdatePreview()
            {
                int year = (int)nudYear.Value;
                int month = cmbMonth.SelectedIndex + 1;
                DateTime startDate = new DateTime(year, month, 1);
                DateTime endDate = startDate.AddMonths(1).AddDays(-1);
                lblPreview.Text = $"{startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}";
            }

            nudYear.ValueChanged += (s, e) => UpdatePreview();
            cmbMonth.SelectedIndexChanged += (s, e) => UpdatePreview();
            UpdatePreview();

            // Buttons panel
            Panel pnlButtons = new Panel
            {
                Location = new Point(25, 180),
                Size = new Size(360, 40),
                BackColor = Color.Transparent
            };

            Button btnOK = new Button
            {
                Text = "Export PDF",
                Location = new Point(80, 5),
                Size = new Size(110, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
            };
            btnOK.MouseEnter += (s, e) => btnOK.BackColor = Color.FromArgb(36, 205, 149);
            btnOK.MouseLeave += (s, e) => btnOK.BackColor = DeepSeekSuccess;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(200, 5),
                Size = new Size(110, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(249, 88, 88);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = DeepSeekDanger;

            pnlButtons.Controls.AddRange(new Control[] { btnOK, btnCancel });

            dialog.Controls.AddRange(new Control[] {
        lblYear, nudYear, lblMonth, cmbMonth,
        pnlPreview, pnlButtons
    });

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                int year = (int)nudYear.Value;
                int month = cmbMonth.SelectedIndex + 1;
                DateTime startDate = new DateTime(year, month, 1);
                DateTime endDate = startDate.AddMonths(1).AddDays(-1);
                return (startDate, endDate);
            }

            return null;
        }

        #endregion

        #region PDF Export - Quick Actions

        // Sales Report PDF Exports
        private async void BtnExportDailySalesPDF_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnDailySalesReport!.Enabled = false;
                btnDailySalesReport.Text = "Generating...";

                DateTime today = DateTime.Today;
                DateTime startDate = today;
                DateTime endDate = today.AddDays(1).AddSeconds(-1);

                await ExportSalesReportToPDF(startDate, endDate, $"Daily_Sales_{today:yyyyMMdd}");

                MessageBox.Show($"Daily sales report for {today:MMMM dd, yyyy} exported successfully!",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting daily sales report: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnDailySalesReport != null)
                {
                    btnDailySalesReport.Enabled = true;
                    btnDailySalesReport.Text = "📄 Export Today's Sales";
                }
            }
        }

        private async void BtnExportMonthlySalesPDF_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedMonth = ShowMonthSelector("Select Month for Sales Report");
                if (!selectedMonth.HasValue) return;

                Cursor = Cursors.WaitCursor;
                btnMonthlySalesReport!.Enabled = false;
                btnMonthlySalesReport.Text = "Generating...";

                var (startDate, endDate) = selectedMonth.Value;
                string fileName = $"Monthly_Sales_{startDate:yyyy_MM}";

                await ExportSalesReportToPDF(startDate, endDate, fileName);

                MessageBox.Show($"Monthly sales report for {startDate:MMMM yyyy} exported successfully!",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting monthly sales report: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnMonthlySalesReport != null)
                {
                    btnMonthlySalesReport.Enabled = true;
                    btnMonthlySalesReport.Text = "📄 Export Monthly Sales";
                }
            }
        }

        // Inventory Report PDF Exports
        private async void BtnExportCurrentInventoryPDF_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnDailyInventoryReport!.Enabled = false;
                btnDailyInventoryReport.Text = "Generating...";

                string fileName = $"Current_Inventory_{DateTime.Now:yyyyMMdd_HHmmss}";
                await ExportInventoryReportToPDF(fileName);

                MessageBox.Show($"Current inventory report exported successfully!\n\nAs of: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting inventory report: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnDailyInventoryReport != null)
                {
                    btnDailyInventoryReport.Enabled = true;
                    btnDailyInventoryReport.Text = "📄 Export Current Inventory";
                }
            }
        }

        private async void BtnExportMonthlyInventoryPDF_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedMonth = ShowMonthSelector("Select Month for Inventory Snapshot");
                if (!selectedMonth.HasValue) return;

                Cursor = Cursors.WaitCursor;
                btnMonthlyInventoryReport!.Enabled = false;
                btnMonthlyInventoryReport.Text = "Generating...";

                var (startDate, endDate) = selectedMonth.Value;
                string fileName = $"Monthly_Inventory_{startDate:yyyy_MM}";

                await ExportInventoryReportToPDF(fileName);

                MessageBox.Show($"Monthly inventory snapshot for {startDate:MMMM yyyy} exported successfully!\n\nNote: Shows current inventory levels.",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting monthly inventory report: {ex.Message}", "Export Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (btnMonthlyInventoryReport != null)
                {
                    btnMonthlyInventoryReport.Enabled = true;
                    btnMonthlyInventoryReport.Text = "📄 Export Monthly Snapshot";
                }
            }
        }

        // Core export methods
        private async Task ExportSalesReportToPDF(DateTime startDate, DateTime endDate, string fileName)
        {
            // Get data
            var allTransactions = dbService.GetAllTransactions();
            var transactions = allTransactions
                .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate && (t.Status == "Completed" || t.Status == "Fulfilled"))
                .ToList();

            decimal totalSales = transactions.Sum(t => t.Total);
            int totalItemsSold = transactions.Sum(t => t.TransactionItems?.Sum(ti => ti.Quantity) ?? 0);
            int totalTransactions = transactions.Count;

            // Build product performance data
            var productPerformanceDict = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();
            foreach (var transaction in transactions)
            {
                if (transaction.TransactionItems != null)
                {
                    foreach (var item in transaction.TransactionItems)
                    {
                        string productName = item.Product?.Name ?? "Unknown Product";
                        if (productPerformanceDict.ContainsKey(item.ProductId))
                        {
                            var existing = productPerformanceDict[item.ProductId];
                            productPerformanceDict[item.ProductId] = (productName, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                        }
                        else
                        {
                            productPerformanceDict[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                        }
                    }
                }
            }

            decimal totalRevenue = productPerformanceDict.Sum(p => p.Value.Revenue);
            var productPerformanceList = new List<SalesProductPerformance>();
            foreach (var p in productPerformanceDict.OrderByDescending(x => x.Value.Revenue))
            {
                decimal percentOfSales = totalRevenue > 0 ? (p.Value.Revenue / totalRevenue) * 100 : 0;
                string performance = percentOfSales >= 20 ? "Best Seller" : percentOfSales >= 10 ? "Good Seller" : "Slow Mover";

                productPerformanceList.Add(new SalesProductPerformance
                {
                    ProductName = p.Value.Name,
                    UnitsSold = p.Value.Quantity,
                    Revenue = p.Value.Revenue,
                    PercentOfSales = percentOfSales,
                    PerformanceRating = performance
                });
            }

            // Build chart data (if needed)
            var chartData = new List<SalesChartDataPoint>();
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                decimal dailySales = transactions.Where(t => t.TransactionDate.Date == date.Date).Sum(t => t.Total);
                chartData.Add(new SalesChartDataPoint { Date = date, Sales = dailySales });
            }

            // Generate PDF
            var pdfService = new PDFExportService();
            byte[] pdfBytes = pdfService.GenerateSalesReportPDF(
                startDate, endDate, totalSales, totalItemsSold, totalTransactions,
                productPerformanceList, chartData);

            // Save file
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF Files|*.pdf";
                saveDialog.FileName = $"{fileName}.pdf";
                saveDialog.Title = "Save Sales Report";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    await File.WriteAllBytesAsync(saveDialog.FileName, pdfBytes);

                    DialogResult openResult = MessageBox.Show("Would you like to open the PDF file?", "Open File",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (openResult == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
        }

        private async Task ExportInventoryReportToPDF(string fileName)
        {
            // Gather inventory data
            var ingredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();
            var inventory = dbService.GetAllInventory();

            int totalIngredients = ingredients.Count;
            int lowStockCount = 0;
            int outOfStockCount = 0;

            var inventoryItems = new List<InventoryItemReport>();

            foreach (var ingredient in ingredients)
            {
                var stock = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                decimal currentStock = stock?.Quantity ?? 0;

                string status = currentStock <= 0 ? "Out of Stock" :
                               currentStock < ingredient.MinimumStock ? "Low Stock" : "In Stock";

                if (status == "Low Stock") lowStockCount++;
                if (status == "Out of Stock") outOfStockCount++;

                inventoryItems.Add(new InventoryItemReport
                {
                    IngredientName = ingredient.Name,
                    CurrentStock = currentStock,
                    Unit = ingredient.Unit ?? "g",
                    MinimumStock = ingredient.MinimumStock,
                    Status = status
                });
            }

            // Generate PDF
            var pdfService = new PDFExportService();
            byte[] pdfBytes = pdfService.GenerateInventoryReportPDF(
                inventoryItems, totalIngredients, lowStockCount, outOfStockCount);

            // Save file
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PDF Files|*.pdf";
                saveDialog.FileName = $"{fileName}.pdf";
                saveDialog.Title = "Save Inventory Report";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    await File.WriteAllBytesAsync(saveDialog.FileName, pdfBytes);

                    // Ask if user wants to open the file
                    DialogResult openResult = MessageBox.Show("Would you like to open the PDF file?", "Open File",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (openResult == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
        }

        #endregion

        #region Order Cancellation Module

        private void ShowCancellationModule()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            // Header
            Panel pnlHeader = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(pnlContent.Width - 60, 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblIcon = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 28, FontStyle.Regular),
                ForeColor = DeepSeekDanger,
                Location = new Point(0, 5),
                AutoSize = true
            };

            Label lblTitle = new Label
            {
                Text = "Order Cancellations",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(0, 15),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblIcon, lblTitle });

            // Create TabControl for Active Orders and Archived/Cancelled
            TabControl tcCancellations = new FlatTabControl
            {
                Location = new Point(30, 90),
                Size = new Size(pnlContent.Width - 60, pnlContent.Height - 120),
                Font = new Font("Segoe UI", 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // Tab 1: Active Orders (For Cancellation)
            TabPage tpActiveOrders = new TabPage("  📋  Active Orders  ")
            {
                BackColor = DeepSeekBg,
                AutoScroll = true,
                Padding = new Padding(15)
            };
            SetupActiveOrdersPanel(tpActiveOrders);

            // Tab 2: Cancelled/Archived Orders
            TabPage tpCancelledOrders = new TabPage("  🗑️  Cancelled Orders  ")
            {
                BackColor = DeepSeekBg,
                AutoScroll = true,
                Padding = new Padding(15)
            };
            SetupCancelledOrdersPanel(tpCancelledOrders);

            tcCancellations.TabPages.Add(tpActiveOrders);
            tcCancellations.TabPages.Add(tpCancelledOrders);

            // Apply custom styling
            StyleTabControl(tcCancellations);

            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Controls.Add(tcCancellations);

            pnlContent.Resize += (s, e) =>
            {
                pnlHeader.Width = pnlContent.Width - 60;
                tcCancellations.Size = new Size(pnlContent.Width - 60, pnlContent.Height - 120);
            };
        }

        private void SetupActiveOrdersPanel(TabPage tabPage)
        {
            int yOffset = 20;
            int panelWidth = tabPage.Width - 40;

            // Search Panel
            Panel pnlSearch = new Panel
            {
                Location = new Point(20, yOffset),
                Size = new Size(panelWidth, 50),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblSearch = new Label
            {
                Text = "Search Order:",
                Location = new Point(0, 12),
                Size = new Size(90, 25),
                ForeColor = DeepSeekTextMuted,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtSearchOrder = new TextBox
            {
                Location = new Point(95, 8),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Order # or Customer...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchOrder.TextChanged += (s, e) => LoadActiveOrders();

            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearchOrder });

            // Active Orders Grid
            Panel pnlGrid = new Panel
            {
                Location = new Point(20, yOffset + 60),
                Size = new Size(panelWidth, 400),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlGrid.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlGrid.Width - 1, pnlGrid.Height - 1);
                }
            };

            Label lblOrdersTitle = new Label
            {
                Text = "Active Orders (Completed Transactions)",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlGrid.Controls.Add(lblOrdersTitle);

            dgvCompletedOrders = CreateDataGridView(new Point(15, 50), new Size(pnlGrid.Width - 30, pnlGrid.Height - 100));
            dgvCompletedOrders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvCompletedOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompletedOrders.Columns.Clear();
            dgvCompletedOrders.Columns.Add("Id", "Order #");
            dgvCompletedOrders.Columns.Add("Date", "Date");
            dgvCompletedOrders.Columns.Add("Items", "Items");
            dgvCompletedOrders.Columns.Add("Total", "Total");
            dgvCompletedOrders.Columns.Add("Cashier", "Cashier");
            dgvCompletedOrders.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvCompletedOrders.Columns["Id"].FillWeight = 20;
            dgvCompletedOrders.Columns["Date"].FillWeight = 20;
            dgvCompletedOrders.Columns["Items"].FillWeight = 15;
            dgvCompletedOrders.Columns["Total"].FillWeight = 15;
            dgvCompletedOrders.Columns["Cashier"].FillWeight = 30;

            dgvCompletedOrders.SelectionChanged += (s, e) => UpdateCancelButtonState();

            pnlGrid.Controls.Add(dgvCompletedOrders);

            // Cancel Order Panel
            Panel pnlCancel = new Panel
            {
                Location = new Point(20, yOffset + 470),
                Size = new Size(panelWidth, 180),  // Reduced height since we removed a row
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlCancel.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlCancel.Width - 1, pnlCancel.Height - 1);
                }
            };

            Label lblCancelTitle = new Label
            {
                Text = "Cancel Selected Order",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekDanger,
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Reason Row
            Label lblReason = new Label
            {
                Text = "Reason:",
                Location = new Point(15, 55),
                Size = new Size(60, 25),
                ForeColor = DeepSeekTextMuted,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            ComboBox cmbReason = new ComboBox
            {
                Location = new Point(85, 52),
                Size = new Size(220, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                Name = "cmbReason"
            };
            cmbReason.Items.AddRange(new object[] {
                "Customer requested cancellation",
                "Order processing error",
                "Item out of stock",
                "Payment issue",
                "Duplicate order",
                "Other"
            });
            cmbReason.SelectedIndex = 0;

            // Notes Row (Moved up)
            Label lblNotes = new Label
            {
                Text = "Notes:",
                Location = new Point(15, 100),
                Size = new Size(60, 25),
                ForeColor = DeepSeekTextMuted,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            TextBox txtNotes = new TextBox
            {
                Location = new Point(85, 97),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Additional notes (optional)...",
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "txtNotes"
            };

            // Cancel Button (Moved up)
            btnCancelOrderTransaction = new Button
            {
                Text = "🚫 Cancel Order",
                Location = new Point(85, 145),
                Size = new Size(150, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };

            btnCancelOrderTransaction.Click += (s, e) =>
            {
                if (dgvCompletedOrders?.CurrentRow == null)
                {
                    MessageBox.Show("Please select an order to cancel.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string orderNumber = dgvCompletedOrders.CurrentRow.Cells["Id"].Value?.ToString() ?? "";
                decimal total = Convert.ToDecimal(dgvCompletedOrders.CurrentRow.Cells["Total"].Value?.ToString()?.Replace("₱", "") ?? "0");
                string reason = cmbReason.SelectedItem?.ToString() ?? "Other";
                string notes = txtNotes.Text; // Not currently used in the new model, but kept for safety

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to request cancellation for Order #{orderNumber}?\n\n" +
                    $"Total Amount: ₱{total:N2}\n" +
                    $"Reason: {reason}\n\n" +
                    "This request will be sent to the Admin queue for approval.",
                    "Confirm Cancellation Request",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var orderNumberValue = dgvCompletedOrders.CurrentRow.Cells["Id"].Value?.ToString();
                        var transaction = dbService.GetAllCompletedTransactions()
                            .FirstOrDefault(t => t.TransactionNumber == orderNumberValue);

                        if (transaction != null)
                        {
                            // 1. Submit the request
                            dbService.RequestCancellation(transaction.Id, userId, reason);

                            // 2. Instantly approve it (Bypass waiting)
                            var pending = dbService.GetPendingCancellations().FirstOrDefault(p => p.TransactionId == transaction.Id);
                            if (pending != null)
                            {
                                dbService.ApproveCancellation(pending.Id, userId);
                            }

                            MessageBox.Show($"Order #{orderNumber} has been cancelled and moved to the archive.",
                                "Order Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh grids
                            LoadActiveOrders();
                            LoadCancellations();

                            // Reset form
                            cmbReason.SelectedIndex = 0;
                            txtNotes.Text = "";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error cancelling order: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            pnlCancel.Controls.AddRange(new Control[] {
                lblCancelTitle,
                lblReason, cmbReason,
                lblNotes, txtNotes,
                btnCancelOrderTransaction
            });

            tabPage.Controls.AddRange(new Control[] { pnlSearch, pnlGrid, pnlCancel });

            // Load data
            LoadActiveOrders();

            pnlCancel.Controls.AddRange(new Control[] { 
    lblCancelTitle, 
    lblReason, cmbReason,
    lblNotes, txtNotes,
    btnCancelOrderTransaction
});

tabPage.Controls.AddRange(new Control[] { pnlSearch, pnlGrid, pnlCancel });

            // Load data
            LoadActiveOrders();
        }

        private void SetupCancelledOrdersPanel(TabPage tabPage)
        {
            int yOffset = 20;
            int panelWidth = tabPage.Width - 40;

            // --- PENDING REQUESTS SECTION ---
            Label lblPendingTitle = new Label
            {
                Text = "Pending Cancellation Requests",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekWarning,
                Location = new Point(20, yOffset),
                AutoSize = true
            };

            DataGridView dgvPending = CreateDataGridView(new Point(20, yOffset + 30), new Size(panelWidth, 150));
            dgvPending.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPending.Columns.Add("Id", "Req ID");
            dgvPending.Columns.Add("OrderNumber", "Order #");
            dgvPending.Columns.Add("RequestedDate", "Requested On");
            dgvPending.Columns.Add("Reason", "Reason");
            dgvPending.Columns.Add("RequestedBy", "Requested By");

            Button btnApprove = new Button { Text = "✔ Approve", Location = new Point(20, yOffset + 190), Size = new Size(100, 35), BackColor = DeepSeekSuccess, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat };
            Button btnReject = new Button { Text = "✖ Reject", Location = new Point(130, yOffset + 190), Size = new Size(100, 35), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat };

            Action loadPending = () =>
            {
                dgvPending.Rows.Clear();
                var pendings = dbService.GetPendingCancellations();
                foreach (var p in pendings)
                {
                    dgvPending.Rows.Add(p.Id, p.TransactionNumber, p.RequestedDate.ToString("g"), p.Reason, p.RequestedByUser?.FullName ?? p.RequestedByUser?.Username);
                }
            };
            loadPending();

            btnApprove.Click += (s, e) =>
            {
                if (dgvPending.CurrentRow == null) return;
                int reqId = Convert.ToInt32(dgvPending.CurrentRow.Cells["Id"].Value);
                try
                {
                    dbService.ApproveCancellation(reqId, userId);
                    MessageBox.Show("Cancellation approved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadPending();
                    LoadCancellations(); // Refresh archive
                    LoadActiveOrders();  // Refresh active (to remove cancelled one)
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            };

            // (You can implement Reject similarly by changing the status to "Rejected")

            // --- ARCHIVE SECTION ---
            Label lblArchiveTitle = new Label
            {
                Text = "Approved Cancellations Archive",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(20, yOffset + 240),
                AutoSize = true
            };

            dgvCancellations = CreateDataGridView(new Point(20, yOffset + 270), new Size(panelWidth, 250));
            dgvCancellations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCancellations.Columns.Add("OrderNumber", "Order #");
            dgvCancellations.Columns.Add("CancelledDate", "Approved Date");
            dgvCancellations.Columns.Add("OriginalAmount", "Original Amount");
            dgvCancellations.Columns.Add("Reason", "Reason");
            dgvCancellations.Columns.Add("CancelledBy", "Approved By");

            // Right-align total amount column in archive
            dgvCancellations.Columns["OriginalAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            LoadCancellations();

            tabPage.Controls.AddRange(new Control[] { lblPendingTitle, dgvPending, btnApprove, btnReject, lblArchiveTitle, dgvCancellations });
        }

        private void LoadActiveOrders()
        {
            if (dgvCompletedOrders == null) return;
            dgvCompletedOrders.Rows.Clear();

            var orders = dbService.GetAllCompletedTransactions();
            string searchText = txtSearchOrder?.Text?.ToLower() ?? "";

            foreach (var order in orders)
            {
                if (!string.IsNullOrEmpty(searchText) &&
                    !order.TransactionNumber.ToLower().Contains(searchText))
                    continue;

                int itemCount = order.TransactionItems?.Count ?? 0;

                dgvCompletedOrders.Rows.Add(
                    order.TransactionNumber,
                    order.TransactionDate.ToString("yyyy-MM-dd HH:mm"),
                    itemCount,
                    $"₱{order.Total:N2}",
                    order.Cashier?.FullName ?? order.Cashier?.Username ?? "Unknown"
                );
            }
        }

        private void LoadCancellations()
        {
            if (dgvCancellations == null) return;
            dgvCancellations.Rows.Clear();

            DateTime startDate = dtpCancelFrom?.Value.Date ?? DateTime.Now.AddDays(-30);
            DateTime endDate = dtpCancelTo?.Value.Date.AddDays(1).AddSeconds(-1) ?? DateTime.Now;

            var cancellations = dbService.GetCancellationsByDateRange(startDate, endDate);

            foreach (var cancel in cancellations)
            {
                // Removed the $"{cancel.RefundAmount:N2}" parameter
                dgvCancellations.Rows.Add(
    cancel.TransactionNumber,
    (cancel.ApprovedDate ?? cancel.RequestedDate).ToString("yyyy-MM-dd HH:mm"),
    $"₱{cancel.OriginalTotal:N2}",
    cancel.Reason ?? "-",
    cancel.ApprovedByUser?.FullName ?? cancel.ApprovedByUser?.Username ?? "Pending"
);

                // Color code rows
                int rowIndex = dgvCancellations.Rows.Count - 1;
                dgvCancellations.Rows[rowIndex].DefaultCellStyle.ForeColor = DeepSeekTextMuted;
            }
        }

        private void UpdateCancelButtonState()
        {
            if (btnCancelOrder != null)
            {
                btnCancelOrder.Enabled = dgvCompletedOrders?.CurrentRow != null;
            }
        }

        private void ShowCancellationDetails()
        {
            if (dgvCancellations?.CurrentRow == null) return;

            string orderNumber = dgvCancellations.CurrentRow.Cells["OrderNumber"].Value?.ToString() ?? "";
            var cancellation = dbService.GetAllCancellations()
                .FirstOrDefault(c => c.TransactionNumber == orderNumber);

            if (cancellation == null) return;

            // Build details string
            string details = $"Order Cancellation Details\n";
            details += "═══════════════════════════════════\n\n";
            details += $"Order Number: {cancellation.TransactionNumber}\n";
            details += $"Requested Date: {cancellation.RequestedDate:yyyy-MM-dd HH:mm:ss}\n";
            details += $"Requested By: {cancellation.RequestedByUser?.FullName ?? "Unknown"}\n";
            details += $"Status: {cancellation.Status}\n";

            if (cancellation.ApprovedDate.HasValue)
            {
                details += $"Approved Date: {cancellation.ApprovedDate.Value:yyyy-MM-dd HH:mm:ss}\n";
                details += $"Approved By: {cancellation.ApprovedByUser?.FullName ?? "Unknown"}\n";
            }

            details += $"Reason: {cancellation.Reason ?? "Not specified"}\n";
            details += $"Original Amount: ₱{cancellation.OriginalTotal:N2}\n";

            if (!string.IsNullOrEmpty(cancellation.Notes))
            {
                details += $"\nNotes: {cancellation.Notes}\n";
            }

            details += "\n═══════════════════════════════════\n";
            details += "Cancelled Items:\n";

            var cancelledItems = dbService.GetCancellationById(cancellation.Id)?.Transaction?.TransactionItems
                ?? new List<TransactionItem>();

            foreach (var item in cancelledItems)
            {
                string sizeInfo = string.IsNullOrEmpty(item.Size) ? "" : $" ({item.Size})";
                details += $"• {item.Product?.Name ?? "Unknown Product"}{sizeInfo} x{item.Quantity} - ₱{item.TotalPrice:N2}\n";
            }

            MessageBox.Show(details, "Cancellation Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCancellations_Click(object sender, EventArgs e)
        {
            ShowCancellationModule();
        }

        #endregion

        #region Report Module

        private TabControl? tcReports;
        private DateTimePicker? dtpReportStart;
        private DateTimePicker? dtpReportEnd;
        private Button? btnGenerateReport;
        private Label? lblTotalSales;
        private Label? lblTotalProductsSold;
        private Label? lblTotalTransactions;
        private DataGridView? dgvProductPerformance;
        private DataGridView? dgvInventoryStatus;
        private Panel? pnlSalesChart;
        private List<SalesChartDataPoint>? salesChartData;

        

        private void BtnReports_Click(object sender, EventArgs e)
        {
            ShowReportModule();
        }

        private void ShowReportModule()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            // Title
            Label lblTitle = new Label
            {
                Text = "Report Module",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            // Tab Control
            tcReports = new FlatTabControl
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100),
                Font = new Font("Segoe UI", 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // Tab 1: Sales Report
            TabPage tpSalesReport = new TabPage("Sales Report");
            tpSalesReport.BackColor = DeepSeekBg;
            tpSalesReport.AutoScroll = true;
            SetupSalesReportPanel(tpSalesReport);

            // Tab 2: Inventory Report
            TabPage tpInventoryReport = new TabPage("Inventory Report");
            tpInventoryReport.BackColor = DeepSeekBg;
            tpInventoryReport.AutoScroll = true;
            SetupInventoryReportPanel(tpInventoryReport);

            tcReports.TabPages.Add(tpSalesReport);
            tcReports.TabPages.Add(tpInventoryReport);

            // Apply custom styling
            StyleTabControl(tcReports);

            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(tcReports);

            // Load initial data
            tpSalesReport.Enter += (s, e) => LoadSalesReport();
            tpInventoryReport.Enter += (s, e) => LoadInventoryReport();
        }

        private void SetupSalesReportPanel(TabPage tabPage)
        {
            // Clear any existing controls
            tabPage.Controls.Clear();
            tabPage.AutoScroll = true;

            int yOffset = 20;
            int panelWidth = tabPage.Width - 40;

            // Quick Action PDF Export Buttons Panel
            Panel pnlQuickActions = new Panel
            {
                Location = new Point(20, yOffset),
                Size = new Size(panelWidth, 45),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            btnDailySalesReport = new Button
            {
                Text = "📄 Export Today's Sales",
                Location = new Point(0, 5),
                Size = new Size(160, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnDailySalesReport.Click += BtnExportDailySalesPDF_Click!;

            btnMonthlySalesReport = new Button
            {
                Text = "📄 Export Monthly Sales",
                Location = new Point(170, 5),
                Size = new Size(160, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnMonthlySalesReport.Click += BtnExportMonthlySalesPDF_Click!;

            pnlQuickActions.Controls.AddRange(new Control[] { btnDailySalesReport, btnMonthlySalesReport });

            // Date Range Selection Panel
            Panel pnlDateRange = new Panel
            {
                Location = new Point(20, yOffset + 55),
                Size = new Size(panelWidth, 60),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlDateRange.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlDateRange.Width - 1, pnlDateRange.Height - 1);
                }
            };

            Label lblFrom = new Label
            {
                Text = "From:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(15, 18),
                AutoSize = true
            };

            dtpReportStart = new DateTimePicker
            {
                Location = new Point(70, 15),
                Size = new Size(200, 35),
                Value = DateTime.Now.AddDays(-30),
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText
            };
            dtpReportStart.ValueChanged += DtpReportStart_ValueChanged!;

            Label lblTo = new Label
            {
                Text = "To:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(290, 18),
                AutoSize = true
            };

            dtpReportEnd = new DateTimePicker
            {
                Location = new Point(330, 15),
                Size = new Size(200, 35),
                Value = DateTime.Now,
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText
            };
            dtpReportEnd.ValueChanged += DtpReportEnd_ValueChanged!;

            btnGenerateReport = new Button
            {
                Text = "Generate Report",
                Location = new Point(550, 15),
                Size = new Size(130, 35),
                BackColor = DeepSeekAccent,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnGenerateReport.Click += BtnGenerateReport_Click!;

            // 1. Create the Preview Button
            Button btnPreviewReport = new Button
            {
                Text = "👁 Preview",
                Location = new Point(690, 15),
                Size = new Size(110, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnPreviewReport.Click += BtnPreviewSalesPDF_Click!;

            // 2. Create the Export Button
            btnExportSalesPDF = new Button
            {
                Text = "📄 Export PDF",
                Location = new Point(810, 15),
                Size = new Size(130, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnExportSalesPDF.Click += BtnExportSalesPDF_Click!;

            // 3. Add ALL THREE buttons to the panel
            pnlDateRange.Controls.AddRange(new Control[] {
                lblFrom, dtpReportStart,
                lblTo, dtpReportEnd,
                btnGenerateReport,
                btnPreviewReport, // <--- This was missing or misnamed previously
                btnExportSalesPDF
            });

            // Summary Cards Panel
            Panel pnlSummary = new Panel
            {
                Location = new Point(20, yOffset + 135),
                Size = new Size(panelWidth, 120),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlSummary.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlSummary.Width - 1, pnlSummary.Height - 1);
                }
            };

            int cardWidth = (pnlSummary.Width - 60) / 3;
            int cardX = 15;

            // Total Sales Card
            Panel pnlTotalSalesCard = CreateSummaryCard("Total Sales Amount", "₱0.00", DeepSeekSuccess, cardX);
            pnlTotalSalesCard.Width = cardWidth;
            lblTotalSales = pnlTotalSalesCard.Controls.OfType<Label>().Last();

            // Total Products Sold Card
            Panel pnlProductsSoldCard = CreateSummaryCard("Products Sold", "0", DeepSeekAccent, cardX + cardWidth + 15);
            pnlProductsSoldCard.Width = cardWidth;
            lblTotalProductsSold = pnlProductsSoldCard.Controls.OfType<Label>().Last();

            // Total Transactions Card
            Panel pnlTransactionsCard = CreateSummaryCard("Number of Transactions", "0", DeepSeekInfo, cardX + (cardWidth + 15) * 2);
            pnlTransactionsCard.Width = cardWidth;
            lblTotalTransactions = pnlTransactionsCard.Controls.OfType<Label>().Last();

            pnlSummary.Controls.AddRange(new Control[] { pnlTotalSalesCard, pnlProductsSoldCard, pnlTransactionsCard });

            // Sales Chart Container
            Panel pnlChartContainer = new Panel
            {
                Location = new Point(20, yOffset + 275),
                Size = new Size(panelWidth, 300),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlChartContainer.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlChartContainer.Width - 1, pnlChartContainer.Height - 1);
                }
            };

            Label lblChartTitle = new Label
            {
                Text = "Sales Trend",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlChartContainer.Controls.Add(lblChartTitle);

            pnlSalesChart = new Panel
            {
                Location = new Point(15, 50),
                Size = new Size(pnlChartContainer.Width - 30, 230),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            pnlSalesChart.Paint += DrawSalesChartReport;
            pnlChartContainer.Controls.Add(pnlSalesChart);

            // Product Performance Grid Container
            Panel pnlPerformanceContainer = new Panel
            {
                Location = new Point(20, yOffset + 595),
                Size = new Size(panelWidth, 350),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            pnlPerformanceContainer.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlPerformanceContainer.Width - 1, pnlPerformanceContainer.Height - 1);
                }
            };

            Label lblPerformanceTitle = new Label
            {
                Text = "Product Performance",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlPerformanceContainer.Controls.Add(lblPerformanceTitle);

            dgvProductPerformance = CreateDataGridView(new Point(15, 50), new Size(pnlPerformanceContainer.Width - 30, pnlPerformanceContainer.Height - 70));
            dgvProductPerformance.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvProductPerformance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Clear existing columns and add new ones
            dgvProductPerformance.Columns.Clear();
            dgvProductPerformance.Columns.Add("Product", "Product");
            dgvProductPerformance.Columns.Add("UnitSold", "Unit Sold");
            dgvProductPerformance.Columns.Add("Revenue", "Revenue");
            dgvProductPerformance.Columns.Add("PercentOfSales", "% of Sales");
            dgvProductPerformance.Columns.Add("Performance", "Performance");

            dgvProductPerformance.Columns["Product"].FillWeight = 35;
            dgvProductPerformance.Columns["UnitSold"].FillWeight = 15;
            dgvProductPerformance.Columns["Revenue"].FillWeight = 20;
            dgvProductPerformance.Columns["PercentOfSales"].FillWeight = 15;
            dgvProductPerformance.Columns["Performance"].FillWeight = 15;

            pnlPerformanceContainer.Controls.Add(dgvProductPerformance);

            tabPage.Controls.AddRange(new Control[] { pnlQuickActions, pnlDateRange, pnlSummary, pnlChartContainer, pnlPerformanceContainer });

            // Handle resize events
            tabPage.Resize += (sender, e) =>
            {
                int newPanelWidth = tabPage.Width - 40;
                pnlQuickActions.Width = newPanelWidth;
                pnlDateRange.Width = newPanelWidth;
                pnlSummary.Width = newPanelWidth;
                pnlChartContainer.Width = newPanelWidth;
                pnlPerformanceContainer.Width = newPanelWidth;
                pnlPerformanceContainer.Height = tabPage.Height - 665;

                if (pnlSalesChart != null)
                {
                    pnlSalesChart.Width = pnlChartContainer.Width - 30;
                }

                if (dgvProductPerformance != null)
                {
                    dgvProductPerformance.Width = pnlPerformanceContainer.Width - 30;
                    dgvProductPerformance.Height = pnlPerformanceContainer.Height - 70;
                }

                // Update card widths on resize
                int newCardWidth = (newPanelWidth - 60) / 3;
                pnlTotalSalesCard.Width = newCardWidth;
                pnlProductsSoldCard.Width = newCardWidth;
                pnlTransactionsCard.Width = newCardWidth;

                pnlProductsSoldCard.Left = 15 + newCardWidth + 15;
                pnlTransactionsCard.Left = 15 + (newCardWidth + 15) * 2;
            };
        }

        private void SetupInventoryReportPanel(TabPage tabPage)
        {
            // Clear any existing controls
            tabPage.Controls.Clear();
            tabPage.AutoScroll = true;

            int yOffset = 20;
            int panelWidth = tabPage.Width - 40;

            // Quick Action PDF Export Buttons Panel
            Panel pnlQuickActions = new Panel
            {
                Location = new Point(20, yOffset),
                Size = new Size(panelWidth, 45),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            btnDailyInventoryReport = new Button
            {
                Text = "📄 Export Current Inventory",
                Location = new Point(0, 5),
                Size = new Size(180, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnDailyInventoryReport.Click += BtnExportCurrentInventoryPDF_Click!;

            // Remove the monthly button - only keep the daily/current button
            pnlQuickActions.Controls.AddRange(new Control[] { btnDailyInventoryReport });

            // Summary Cards Panel
            Panel pnlSummary = new Panel
            {
                Location = new Point(20, yOffset + 55),
                Size = new Size(panelWidth, 120),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlSummary.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlSummary.Width - 1, pnlSummary.Height - 1);
                }
            };

            var ingredients = dbService.GetAllIngredients();
            var inventory = dbService.GetAllInventory();

            int totalIngredients = ingredients.Count(i => i.IsActive);
            int lowStockCount = 0;
            int outOfStockCount = 0;

            foreach (var ingredient in ingredients.Where(i => i.IsActive))
            {
                var stock = inventory.FirstOrDefault(inv => inv.IngredientId == ingredient.Id);
                decimal currentStock = stock?.Quantity ?? 0;
                if (currentStock <= 0) outOfStockCount++;
                else if (currentStock < ingredient.MinimumStock) lowStockCount++;
            }

            int cardWidth = (pnlSummary.Width - 60) / 3;
            int cardX = 15;

            // Total Ingredients Card
            Panel pnlTotalIngredientsCard = CreateSummaryCard("Total Ingredients", totalIngredients.ToString(), DeepSeekSuccess, cardX);
            pnlTotalIngredientsCard.Width = cardWidth;

            // Low Stock Card
            Panel pnlLowStockCard = CreateSummaryCard("Low Stock", lowStockCount.ToString(), DeepSeekWarning, cardX + cardWidth + 15);
            pnlLowStockCard.Width = cardWidth;

            // Out of Stock Card
            Panel pnlOutOfStockCard = CreateSummaryCard("Out of Stock", outOfStockCount.ToString(), DeepSeekDanger, cardX + (cardWidth + 15) * 2);
            pnlOutOfStockCard.Width = cardWidth;

            pnlSummary.Controls.AddRange(new Control[] { pnlTotalIngredientsCard, pnlLowStockCard, pnlOutOfStockCard });

            // Export Button Panel
            Panel pnlExport = new Panel
            {
                Location = new Point(20, yOffset + 185),
                Size = new Size(panelWidth, 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            btnExportInventoryPDF = new Button
            {
                Text = "📄 Export PDF",
                Location = new Point(0, 8),
                Size = new Size(150, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnExportInventoryPDF.Click += BtnExportInventoryPDF_Click!;
            pnlExport.Controls.Add(btnExportInventoryPDF);

            // Inventory Status Grid Container
            Panel pnlInventoryContainer = new Panel
            {
                Location = new Point(20, yOffset + 245),
                Size = new Size(panelWidth, tabPage.Height - 285),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            pnlInventoryContainer.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlInventoryContainer.Width - 1, pnlInventoryContainer.Height - 1);
                }
            };

            Label lblInventoryTitle = new Label
            {
                Text = "Current Inventory Status",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };
            pnlInventoryContainer.Controls.Add(lblInventoryTitle);

            // Create DataGridView with proper sizing
            dgvInventoryStatus = CreateDataGridView(new Point(15, 55), new Size(pnlInventoryContainer.Width - 30, pnlInventoryContainer.Height - 70));
            dgvInventoryStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvInventoryStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Clear existing columns and add new ones
            dgvInventoryStatus.Columns.Clear();
            dgvInventoryStatus.Columns.Add("Ingredient", "Ingredient");
            dgvInventoryStatus.Columns.Add("CurrentStock", "Current Stock");
            dgvInventoryStatus.Columns.Add("Unit", "Unit");
            dgvInventoryStatus.Columns.Add("MinThreshold", "Min Threshold");
            dgvInventoryStatus.Columns.Add("Status", "Status");

            // Set column fill weights
            dgvInventoryStatus.Columns["Ingredient"].FillWeight = 40;
            dgvInventoryStatus.Columns["CurrentStock"].FillWeight = 20;
            dgvInventoryStatus.Columns["Unit"].FillWeight = 10;
            dgvInventoryStatus.Columns["MinThreshold"].FillWeight = 15;
            dgvInventoryStatus.Columns["Status"].FillWeight = 15;

            pnlInventoryContainer.Controls.Add(dgvInventoryStatus);

            tabPage.Controls.AddRange(new Control[] { pnlQuickActions, pnlSummary, pnlExport, pnlInventoryContainer });

            // Handle resize events
            tabPage.Resize += (sender, e) =>
            {
                int newPanelWidth = tabPage.Width - 40;
                pnlQuickActions.Width = newPanelWidth;
                pnlSummary.Width = newPanelWidth;
                pnlExport.Width = newPanelWidth;
                pnlInventoryContainer.Width = newPanelWidth;
                pnlInventoryContainer.Height = tabPage.Height - 305;

                if (dgvInventoryStatus != null)
                {
                    dgvInventoryStatus.Width = pnlInventoryContainer.Width - 30;
                    dgvInventoryStatus.Height = pnlInventoryContainer.Height - 70;
                }

                // Update card widths on resize
                int newCardWidth = (newPanelWidth - 60) / 3;
                pnlTotalIngredientsCard.Width = newCardWidth;
                pnlLowStockCard.Width = newCardWidth;
                pnlOutOfStockCard.Width = newCardWidth;

                pnlLowStockCard.Left = 15 + newCardWidth + 15;
                pnlOutOfStockCard.Left = 15 + (newCardWidth + 15) * 2;
            };

            // Load data
            LoadInventoryReport();
        }

        private Panel CreateSummaryCard(string title, string value, Color accentColor, int xPosition)
        {
            Panel card = new Panel
            {
                Size = new Size(300, 90), // Default size, will be adjusted
                Location = new Point(xPosition, 15),
                BackColor = DeepSeekBg,
                BorderStyle = BorderStyle.None
            };
            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(accentColor, 2))
                {
                    e.Graphics.DrawLine(pen, 0, 0, card.Width, 0);
                }
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(15, 45),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue });
            return card;
        }

        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            // Clear existing data
            if (dgvProductPerformance != null)
            {
                dgvProductPerformance.Rows.Clear();
            }

            // Load the sales report data
            LoadSalesReport();

            // Refresh the chart
            if (pnlSalesChart != null)
            {
                pnlSalesChart.Invalidate();
            }
        }

        private void LoadSalesReport()
        {
            if (dtpReportStart == null || dtpReportEnd == null) return;

            DateTime startDate = dtpReportStart.Value.Date;
            DateTime endDate = dtpReportEnd.Value.Date.AddDays(1).AddSeconds(-1);

            // 1. Get ALL transactions from the DB
            var allTransactions = dbService.GetAllTransactions();

            // 2. Filter them (this is where we include Fulfilled)
            var transactions = allTransactions
                .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate
                         && (t.Status == "Completed" || t.Status == "Fulfilled"))
                .ToList();

            decimal totalSales = transactions.Sum(t => t.Total);
            int totalItemsSold = transactions.Sum(t => t.TransactionItems?.Sum(ti => ti.Quantity) ?? 0);
            int totalTransactions = transactions.Count;

            // Update summary labels
            if (lblTotalSales != null) lblTotalSales.Text = $"₱{totalSales:N2}";
            if (lblTotalProductsSold != null) lblTotalProductsSold.Text = totalItemsSold.ToString();
            if (lblTotalTransactions != null) lblTotalTransactions.Text = totalTransactions.ToString();

            // Get ALL active products
            var allProducts = dbService.GetAllProducts().Where(p => p.IsActive).ToList();

            // Build sales data from transactions
            var salesData = new Dictionary<int, (string Name, int Quantity, decimal Revenue)>();

            foreach (var product in allProducts)
            {
                salesData[product.Id] = (product.Name, 0, 0m);
            }

            // Populate sales data from transactions
            foreach (var transaction in transactions)
            {
                if (transaction.TransactionItems != null)
                {
                    foreach (var item in transaction.TransactionItems)
                    {
                        string productName = item.Product?.Name ?? "Unknown Product";
                        if (productName == "Unknown Product" && item.ProductId > 0)
                        {
                            var product = dbService.GetProductById(item.ProductId);
                            productName = product?.Name ?? $"Product #{item.ProductId}";
                        }

                        if (salesData.ContainsKey(item.ProductId))
                        {
                            var existing = salesData[item.ProductId];
                            salesData[item.ProductId] = (existing.Name, existing.Quantity + item.Quantity, existing.Revenue + (item.UnitPrice * item.Quantity));
                        }
                        else
                        {
                            salesData[item.ProductId] = (productName, item.Quantity, item.UnitPrice * item.Quantity);
                        }
                    }
                }
            }

            // Update product performance grid
            if (dgvProductPerformance != null)
            {
                dgvProductPerformance.Rows.Clear();

                var sortedProducts = salesData.OrderByDescending(p => p.Value.Revenue).ToList();
                decimal totalRevenue = sortedProducts.Sum(p => p.Value.Revenue);

                foreach (var product in sortedProducts)
                {
                    decimal percentOfSales = totalRevenue > 0 ? (product.Value.Revenue / totalRevenue) * 100 : 0;
                    string performance;
                    Color perfColor;

                    if (product.Value.Quantity == 0)
                    {
                        performance = "No Sales";
                        perfColor = DeepSeekTextMuted;
                    }
                    else if (percentOfSales >= 20)
                    {
                        performance = "Best Seller";
                        perfColor = DeepSeekSuccess;
                    }
                    else if (percentOfSales >= 10)
                    {
                        performance = "Good Seller";
                        perfColor = DeepSeekInfo;
                    }
                    else
                    {
                        performance = "Slow Mover";
                        perfColor = DeepSeekWarning;
                    }

                    int rowIndex = dgvProductPerformance.Rows.Add(
                        product.Value.Name,
                        product.Value.Quantity,
                        $"₱{product.Value.Revenue:N2}",
                        $"{percentOfSales:F2}%",
                        performance
                    );

                    if (rowIndex >= 0 && dgvProductPerformance.Rows[rowIndex].Cells["Performance"] != null)
                    {
                        dgvProductPerformance.Rows[rowIndex].Cells["Performance"].Style.ForeColor = perfColor;

                        if (product.Value.Quantity == 0)
                        {
                            dgvProductPerformance.Rows[rowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Italic);
                            dgvProductPerformance.Rows[rowIndex].DefaultCellStyle.ForeColor = DeepSeekTextMuted;
                        }
                    }
                }
            }

            // Build chart data
            salesChartData = new List<SalesChartDataPoint>();
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                decimal dailySales = transactions.Where(t => t.TransactionDate.Date == date.Date).Sum(t => t.Total);
                salesChartData.Add(new SalesChartDataPoint { Date = date, Sales = dailySales });
            }

            // Refresh chart
            if (pnlSalesChart != null)
            {
                pnlSalesChart.Invalidate();
            }
        }

        private void DrawSalesChartReport(object sender, PaintEventArgs e)
        {
            if (salesChartData == null || salesChartData.Count == 0)
            {
                Panel pnl = sender as Panel;
                if (pnl != null)
                {
                    using (SolidBrush textBrush = new SolidBrush(DeepSeekTextMuted))
                    using (Font font = new Font("Segoe UI", 14))
                    {
                        string message = "No sales data available for selected date range";
                        SizeF textSize = e.Graphics.MeasureString(message, font);
                        float x = (pnl.Width - textSize.Width) / 2;
                        float y = (pnl.Height - textSize.Height) / 2;
                        e.Graphics.DrawString(message, font, textBrush, x, y);
                    }
                }
                return;
            }

            Panel pnlChart = sender as Panel;
            if (pnlChart == null) return;

            int chartTop = 20;
            int chartHeight = pnlChart.Height - 60;
            int baseY = chartTop + chartHeight;
            int startX = 50;

            int barCount = salesChartData.Count;
            decimal maxSales = salesChartData.Max(d => d.Sales);
            if (maxSales == 0) maxSales = 1;

            int availableWidth = pnlChart.Width - 100;
            int barWidth = Math.Max(3, availableWidth / barCount - 2);
            int spacing = Math.Max(1, (availableWidth - (barWidth * barCount)) / (barCount + 1));

            bool useLineChart = barWidth < 8;

            using (Pen gridPen = new Pen(Color.FromArgb(60, 60, 70), 1))
            using (SolidBrush barBrush = new SolidBrush(DeepSeekAccent))
            using (Pen linePen = new Pen(DeepSeekAccent, 2))
            using (SolidBrush textBrush = new SolidBrush(DeepSeekText))
            using (SolidBrush mutedBrush = new SolidBrush(DeepSeekTextMuted))
            using (Font dayFont = new Font("Segoe UI", 7))
            using (Font amountFont = new Font("Segoe UI", 7))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int yPos = baseY - (i * chartHeight / 4);
                    e.Graphics.DrawLine(gridPen, startX - 10, yPos, pnlChart.Width - 20, yPos);

                    string valueLabel = $"₱{(maxSales * i / 4):F0}";
                    SizeF labelSize = e.Graphics.MeasureString(valueLabel, amountFont);
                    e.Graphics.DrawString(valueLabel, amountFont, mutedBrush, startX - 30 - labelSize.Width, yPos - 8);
                }

                if (useLineChart)
                {
                    List<Point> points = new List<Point>();
                    for (int i = 0; i < barCount; i++)
                    {
                        int barHeight = (int)((salesChartData[i].Sales / maxSales) * chartHeight);
                        int xPos = startX + spacing + i * (barWidth + spacing);
                        int yPos = baseY - barHeight;
                        points.Add(new Point(xPos + barWidth / 2, yPos));

                        e.Graphics.FillEllipse(barBrush, xPos + barWidth / 2 - 3, yPos - 3, 6, 6);

                        if (i % 5 == 0 || i == barCount - 1)
                        {
                            string dateLabel = salesChartData[i].Date.ToString("MM/dd");
                            SizeF daySize = e.Graphics.MeasureString(dateLabel, dayFont);
                            e.Graphics.DrawString(dateLabel, dayFont, textBrush, xPos + barWidth / 2 - daySize.Width / 2, baseY + 5);
                        }
                    }

                    if (points.Count > 1)
                    {
                        e.Graphics.DrawLines(linePen, points.ToArray());
                    }
                }
                else
                {
                    for (int i = 0; i < barCount; i++)
                    {
                        int barHeight = (int)((salesChartData[i].Sales / maxSales) * chartHeight);
                        if (barHeight < 2 && salesChartData[i].Sales > 0) barHeight = 2;

                        int xPos = startX + spacing + i * (barWidth + spacing);
                        int yPos = baseY - barHeight;

                        e.Graphics.FillRectangle(barBrush, xPos, yPos, barWidth, barHeight);

                        if (i % 5 == 0 || i == barCount - 1)
                        {
                            string dateLabel = salesChartData[i].Date.ToString("MM/dd");
                            SizeF daySize = e.Graphics.MeasureString(dateLabel, dayFont);
                            e.Graphics.DrawString(dateLabel, dayFont, textBrush, xPos + (barWidth - daySize.Width) / 2, baseY + 5);
                        }

                        if (salesChartData[i].Sales > maxSales * 0.1m)
                        {
                            string amountText = $"₱{Math.Round(salesChartData[i].Sales, 0)}";
                            SizeF amountSize = e.Graphics.MeasureString(amountText, amountFont);
                            e.Graphics.DrawString(amountText, amountFont, textBrush, xPos + (barWidth - amountSize.Width) / 2, yPos - 15);
                        }
                    }
                }
            }
        }

        private void LoadInventoryReport()
        {
            if (dgvInventoryStatus == null) return;

            dgvInventoryStatus.Rows.Clear();
            var ingredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();
            var inventory = dbService.GetAllInventory();

            foreach (var ingredient in ingredients)
            {
                var stock = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                decimal currentStock = stock?.Quantity ?? 0;

                string status = currentStock <= 0 ? "Out of Stock" :
                               currentStock < ingredient.MinimumStock ? "Low Stock" : "In Stock";
                Color statusColor = currentStock <= 0 ? DeepSeekDanger :
                                   currentStock < ingredient.MinimumStock ? DeepSeekWarning : DeepSeekSuccess;

                int rowIndex = dgvInventoryStatus.Rows.Add(
    ingredient.Name,
    $"{currentStock:F1} {ingredient.Unit ?? "g"}",
    ingredient.Unit ?? "g",
    $"{ingredient.MinimumStock} {ingredient.Unit ?? "g"}",
    status
);
                dgvInventoryStatus.Rows[rowIndex].Cells["Status"].Style.ForeColor = statusColor;
                dgvInventoryStatus.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
        }

        #endregion

        #region Ingredient Library Management

        private void ShowIngredientLibrary()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            // 1. Title
            Label lblTitle = new Label
            {
                Text = "Inventory",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            // 2. Stats Panel
            Panel pnlStats = new Panel
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, 80),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlStats.Paint += (s, e) => { using (Pen pen = new Pen(DeepSeekBorder)) e.Graphics.DrawRectangle(pen, 0, 0, pnlStats.Width - 1, pnlStats.Height - 1); };

            var ingredients = dbService.GetAllIngredients();
            var inventory = dbService.GetAllInventory();

            // We recalculate these dynamically in the button clicks, but we need initial values
            int totalIngredients = ingredients.Count(i => i.ItemType == "Ingredient" || i.ItemType == null);
            int totalMaterials = ingredients.Count(i => i.ItemType == "Material");
            int lowStockCount = 0, outOfStockCount = 0;

            foreach (var ingredient in ingredients.Where(i => i.IsActive))
            {
                var ingredientInventory = inventory.FirstOrDefault(inv => inv.IngredientId == ingredient.Id);
                decimal currentStock = ingredientInventory?.Quantity ?? 0;
                if (currentStock <= 0) outOfStockCount++;
                else if (currentStock < ingredient.MinimumStock) lowStockCount++;
            }

            Label lblTotalIng = new Label { Text = $"Ingredients: {totalIngredients}", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(30, 30), AutoSize = true };
            Label lblTotalMat = new Label { Text = $"Materials: {totalMaterials}", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DeepSeekInfo, Location = new Point(200, 30), AutoSize = true };

            // Changed to clickable buttons with visual hover states
            Button btnLowStock = new Button
            {
                Text = $"Low Stock: {lowStockCount}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekWarning,
                Location = new Point(360, 22),
                Size = new Size(160, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnLowStock.FlatAppearance.BorderSize = 0;
            btnLowStock.Click += (s, e) => {
                currentStockFilter = (currentStockFilter == "Low") ? "All" : "Low";
                LoadIngredientLibrary();
            };

            Button btnOutOfStock = new Button
            {
                Text = $"Out of Stock: {outOfStockCount}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekDanger,
                Location = new Point(530, 22),
                Size = new Size(180, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnOutOfStock.FlatAppearance.BorderSize = 0;
            btnOutOfStock.Click += (s, e) => {
                currentStockFilter = (currentStockFilter == "Out") ? "All" : "Out";
                LoadIngredientLibrary();
            };

            pnlStats.Controls.AddRange(new Control[] { lblTotalIng, lblTotalMat, btnLowStock, btnOutOfStock });

            // 3. Search & Actions Panel
            Panel pnlSearch = new Panel
            {
                Location = new Point(30, 160),
                Size = new Size(pnlContent.Width - 60, 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtSearchIngredient = new TextBox
            {
                Location = new Point(0, 8),
                Size = new Size(250, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Search items...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchIngredient.TextChanged += TxtSearchIngredient_TextChanged!;

            cmbInventoryFilter = new ComboBox
            {
                Location = new Point(260, 8),
                Size = new Size(130, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                Font = new Font("Segoe UI", 11)
            };
            cmbInventoryFilter.Items.AddRange(new object[] { "All Items", "Ingredients", "Materials" });
            cmbInventoryFilter.SelectedIndex = 0;
            cmbInventoryFilter.SelectedIndexChanged += (s, e) => LoadIngredientLibrary();

            Button btnAddIngredient = new Button
            {
                Text = "+ Add New Item",
                Location = new Point(400, 8),
                Size = new Size(140, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddIngredient.Click += BtnAddIngredientLib_Click!;

            Button btnEditSelected = new Button
            {
                Text = "Edit Selected",
                Location = new Point(550, 8),
                Size = new Size(120, 35),
                BackColor = DeepSeekAccent,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnEditSelected.Click += BtnEditSelectedIngredient_Click!;

            Button btnToggleSelected = new Button
            {
                Text = "Toggle Status",
                Location = new Point(680, 8),
                Size = new Size(120, 35),
                BackColor = DeepSeekWarning,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnToggleSelected.Click += BtnToggleSelectedIngredient_Click!;

            Button btnReorder = new Button
            {
                Text = "🔄 Reorder",
                Location = new Point(810, 8),
                Size = new Size(110, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };
            btnReorder.Click += BtnReorderIngredient_Click!;

            // ▼▼▼ NEW DISPOSE BUTTON ▼▼▼
            Button btnDisposeItem = new Button
            {
                Text = "🗑 Dispose",
                Location = new Point(930, 8),
                Size = new Size(110, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };

            btnDisposeItem.Click += (s, e) =>
            {
                if (dgvIngredientLibrary?.CurrentRow == null)
                {
                    MessageBox.Show("Please select an item to dispose.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string ingredientName = dgvIngredientLibrary.CurrentRow.Cells["Name"].Value?.ToString();
                if (string.IsNullOrEmpty(ingredientName)) return;

                var ingredient = dbService.GetAllIngredients().FirstOrDefault(i => i.Name == ingredientName);
                if (ingredient != null)
                {
                    ShowDisposalDialog(ingredient);
                }
            };

            pnlSearch.Controls.AddRange(new Control[] { txtSearchIngredient, cmbInventoryFilter, btnAddIngredient, btnEditSelected, btnToggleSelected, btnReorder, btnDisposeItem });

            // 4. The Single Table
            dgvIngredientLibrary = CreateDataGridView(new Point(30, 220), new Size(pnlContent.Width - 60, 300));

            // CRITICAL FIX: Remove the Bottom anchor so our resize code has full control over the height
            dgvIngredientLibrary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dgvIngredientLibrary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvIngredientLibrary.Columns.Add("Name", "Name");
            dgvIngredientLibrary.Columns.Add("Type", "Type");
            dgvIngredientLibrary.Columns.Add("Unit", "Unit");
            dgvIngredientLibrary.Columns.Add("MinStock", "Min Stock");
            dgvIngredientLibrary.Columns.Add("StockLeft", "Stock Left");
            dgvIngredientLibrary.Columns.Add("Status", "Status");

            dgvIngredientLibrary.Columns["Name"].FillWeight = 30;
            dgvIngredientLibrary.Columns["Type"].FillWeight = 15;
            dgvIngredientLibrary.Columns["Unit"].FillWeight = 10;
            dgvIngredientLibrary.Columns["MinStock"].FillWeight = 15;
            dgvIngredientLibrary.Columns["StockLeft"].FillWeight = 15;
            dgvIngredientLibrary.Columns["Status"].FillWeight = 15;
            dgvIngredientLibrary.SelectionChanged += DgvIngredientLibrary_SelectionChanged!;

            // 5. Stock Adjustment Panel
            pnlStockAdjustment = new Panel
            {
                Size = new Size(pnlContent.Width - 60, 60),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlStockAdjustment.Paint += (s, e) => { using (Pen pen = new Pen(DeepSeekBorder)) e.Graphics.DrawRectangle(pen, 0, 0, pnlStockAdjustment.Width - 1, pnlStockAdjustment.Height - 1); };

            Label lblAdjustTitle = new Label { Text = "Adjust Stock:", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(15, 20), AutoSize = true };
            lblSelectedIngredient = new Label { Text = "None selected", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = DeepSeekAccent, Location = new Point(130, 20), AutoSize = true, MaximumSize = new Size(300, 0) };
            cmbAdjustOperation = new ComboBox { Location = new Point(450, 15), Size = new Size(80, 35), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = DeepSeekSurface, ForeColor = DeepSeekText };
            cmbAdjustOperation.Items.AddRange(new object[] { "+ Add", "- Subtract" });
            cmbAdjustOperation.SelectedIndex = 0;
            nudAdjustQuantity = new NumericUpDown { Location = new Point(540, 15), Size = new Size(100, 35), Minimum = 0.1m, Maximum = 10000000, DecimalPlaces = 1, Value = 1, BackColor = DeepSeekSurface, ForeColor = DeepSeekText };
            Button btnApplyAdjustment = new Button { Text = "Apply", Location = new Point(660, 15), Size = new Size(100, 35), BackColor = DeepSeekAccent, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnApplyAdjustment.Click += BtnApplyAdjustment_Click!;
            pnlStockAdjustment.Controls.AddRange(new Control[] { lblAdjustTitle, lblSelectedIngredient, cmbAdjustOperation, nudAdjustQuantity, btnApplyAdjustment });

            // 6. Form Panel
            pnlIngredientForm = new Panel
            {
                Size = new Size(pnlContent.Width - 60, 300), // Increased height from 260 to 300
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormTitle = new Label { Text = "Item Details", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(15, 10), AutoSize = true };

            // Left Side (Item Details)
            Label lblIngName = new Label { Text = "Name*:", Location = new Point(15, 50), AutoSize = true, ForeColor = DeepSeekTextMuted };
            txtIngredientName = new TextBox { Location = new Point(120, 47), Size = new Size(220, 30), BackColor = DeepSeekBg, ForeColor = DeepSeekText };

            Label lblUnit = new Label { Text = "Base Unit*:", Location = new Point(15, 85), AutoSize = true, ForeColor = DeepSeekTextMuted };
            cmbIngredientUnit = new ComboBox { Location = new Point(120, 82), Size = new Size(100, 30), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = DeepSeekBg, ForeColor = DeepSeekText };
            cmbIngredientUnit.Items.AddRange(new object[] { "g", "kg", "ml", "L", "pcs" });
            cmbIngredientUnit.SelectedIndex = 0;

            Label lblType = new Label { Text = "Type:", Location = new Point(240, 85), AutoSize = true, ForeColor = DeepSeekTextMuted };
            cmbItemType = new ComboBox { Location = new Point(290, 82), Size = new Size(110, 30), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = DeepSeekBg, ForeColor = DeepSeekText };
            cmbItemType.Items.AddRange(new object[] { "Ingredient", "Material" });
            cmbItemType.SelectedIndex = 0;

            Label lblMinStock = new Label { Text = "Min Stock:", Location = new Point(15, 125), AutoSize = true, ForeColor = DeepSeekTextMuted };
            nudMinimumStock = new NumericUpDown { Location = new Point(120, 122), Size = new Size(100, 30), Minimum = 0, Maximum = 100000, Value = 10, BackColor = DeepSeekBg, ForeColor = DeepSeekText };

            Label lblReorder = new Label { Text = "Reorder Point:", Location = new Point(15, 165), AutoSize = true, ForeColor = DeepSeekTextMuted };
            nudReorderPoint = new NumericUpDown { Location = new Point(120, 162), Size = new Size(100, 30), Minimum = 0, Maximum = 100000, Value = 10, BackColor = DeepSeekBg, ForeColor = DeepSeekText };
            chkIngredientActive = new CheckBox { Text = "Active", Location = new Point(240, 162), Checked = true, AutoSize = true, ForeColor = DeepSeekText };

            // Right Side (Packaging Variants)
            Label lblDivider = new Label { Text = "Packaging Variants", Location = new Point(420, 15), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = DeepSeekAccent };

            // ▼▼▼ MOVE THIS UP SO THE DOUBLE CLICK EVENT CAN SEE IT ▼▼▼
            Button btnCancelVariantEdit = new Button { Text = "Cancel Edit", Location = new Point(420, 255), Size = new Size(100, 25), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Visible = false };
            btnCancelVariantEdit.Click += (s, ev) =>
            {
                editingVariantIndex = null;
                txtVariantName.Text = "";
                nudVariantQty.Value = 1;
                btnAddVariant.Text = "+ Add";
                btnAddVariant.BackColor = DeepSeekInfo;
                btnCancelVariantEdit.Visible = false;
            };
            // ▲▲▲ END OF MOVE ▲▲▲

            dgvPackagingVariants = CreateDataGridView(new Point(420, 50), new Size(450, 150)); // Made grid taller
            dgvPackagingVariants.Columns.Add("Name", "Pack Name");
            dgvPackagingVariants.Columns.Add("Qty", "Quantity");
            dgvPackagingVariants.Columns.Add("Unit", "Unit");

            // ▼▼▼ DOUBLE CLICK TO EDIT ▼▼▼
            dgvPackagingVariants.CellDoubleClick += (s, ev) =>
            {
                if (ev.RowIndex >= 0)
                {
                    editingVariantIndex = ev.RowIndex;
                    var variant = currentVariants[ev.RowIndex];

                    txtVariantName.Text = variant.VariantName;
                    nudVariantQty.Value = variant.Quantity;
                    cmbVariantUnit.SelectedItem = variant.Unit;

                    btnAddVariant.Text = "💾 Save";
                    btnAddVariant.BackColor = DeepSeekSuccess;
                    btnCancelVariantEdit.Visible = true;
                }
            };

            // Sub-panel for inputs to make it look clean
            Panel pnlVariantInputs = new Panel
            {
                Location = new Point(420, 210),
                Size = new Size(450, 40),
                BackColor = DeepSeekBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            txtVariantName = new TextBox { Location = new Point(5, 7), Size = new Size(180, 25), PlaceholderText = "e.g. 500g Pack", BackColor = DeepSeekSurface, ForeColor = DeepSeekText, BorderStyle = BorderStyle.None };
            nudVariantQty = new NumericUpDown { Location = new Point(190, 7), Size = new Size(70, 25), Minimum = 0.1m, Maximum = 100000, DecimalPlaces = 2, Value = 1, BackColor = DeepSeekSurface, ForeColor = DeepSeekText, BorderStyle = BorderStyle.None };
            cmbVariantUnit = new ComboBox { Location = new Point(265, 7), Size = new Size(60, 25), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = DeepSeekSurface, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat };
            cmbVariantUnit.Items.AddRange(new object[] { "g", "kg", "ml", "L", "pcs" });
            cmbVariantUnit.SelectedIndex = 0;

            btnAddVariant = new Button { Text = "+ Add", Location = new Point(330, 5), Size = new Size(110, 28), BackColor = DeepSeekInfo, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnAddVariant.Click += BtnAddVariant_Click!;

            pnlVariantInputs.Controls.AddRange(new Control[] { txtVariantName, nudVariantQty, cmbVariantUnit, btnAddVariant });

            // Action Buttons
            btnSaveIngredient = new Button { Text = "Save Item", Location = new Point(15, 245), Size = new Size(120, 35), BackColor = DeepSeekSuccess, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatAppearance = { BorderSize = 0 } };
            btnSaveIngredient.Click += BtnSaveIngredient_Click!;

            btnCancelIngredient = new Button { Text = "Cancel", Location = new Point(145, 245), Size = new Size(100, 35), BackColor = DeepSeekTextMuted, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatAppearance = { BorderSize = 0 } };
            btnCancelIngredient.Click += (s, e) => { pnlIngredientForm.Visible = false; ClearIngredientForm(); };

            // btnDeleteIngredient = new Button { Text = "Delete", Location = new Point(255, 245), Size = new Size(100, 35), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatAppearance = { BorderSize = 0 } };
            // btnDeleteIngredient.Click += BtnDeleteIngredient_Click!;

            pnlIngredientForm.Controls.AddRange(new Control[] {
                lblFormTitle,
                lblIngName, txtIngredientName,
                lblUnit, cmbIngredientUnit,
                lblType, cmbItemType,
                lblMinStock, nudMinimumStock,
                lblReorder, nudReorderPoint,
                chkIngredientActive,
                lblDivider,
                dgvPackagingVariants,
                pnlVariantInputs,
                btnCancelVariantEdit,
                btnSaveIngredient, btnCancelIngredient
            });

            // Add to main content
            pnlContent.Controls.AddRange(new Control[] {
                lblTitle, pnlStats, pnlSearch, dgvIngredientLibrary, pnlStockAdjustment, pnlIngredientForm
            });

            LoadIngredientLibrary();

            // Handle Resize
            Action resizeLayout = () =>
            {
                pnlStats.Width = pnlContent.Width - 60;
                pnlSearch.Width = pnlContent.Width - 60;
                pnlIngredientForm.Width = pnlContent.Width - 60;
                pnlStockAdjustment.Width = pnlContent.Width - 60;
                dgvIngredientLibrary.Width = pnlContent.Width - 60;

                int bottomMargin = 15;

                // 1. Calculate bottom panels first (from bottom, up)
                pnlIngredientForm.Location = new Point(30, pnlContent.Height - pnlIngredientForm.Height - bottomMargin);
                pnlStockAdjustment.Location = new Point(30, pnlIngredientForm.Location.Y - pnlStockAdjustment.Height - bottomMargin);

                // 2. Now that the Adjust Stock panel is positioned, stretch the grid to meet it
                int gridHeight = pnlStockAdjustment.Location.Y - dgvIngredientLibrary.Location.Y - bottomMargin;
                dgvIngredientLibrary.Height = Math.Max(100, gridHeight); // Keep a minimum height of 100px
            };

            // Hook the action to the Resize event
            pnlContent.Resize += (s, e) => resizeLayout();

            // Manually trigger the logic once to set the initial layout correctly
            resizeLayout();
        }


        private void BtnAddVariant_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVariantName?.Text))
            {
                MessageBox.Show("Please enter a pack name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If editing an existing variant
            if (editingVariantIndex.HasValue && editingVariantIndex.Value < currentVariants.Count)
            {
                var variant = currentVariants[editingVariantIndex.Value];
                variant.VariantName = txtVariantName.Text.Trim();
                variant.Quantity = nudVariantQty?.Value ?? 1;
                variant.Unit = cmbVariantUnit?.SelectedItem?.ToString() ?? "g";

                editingVariantIndex = null;
                btnAddVariant.Text = "+ Add";
                btnAddVariant.BackColor = DeepSeekInfo;
            }
            else
            {
                // Add new variant
                var newVariant = new PackagingVariant
                {
                    IngredientId = selectedIngredientId ?? 0,
                    VariantName = txtVariantName.Text.Trim(),
                    Quantity = nudVariantQty?.Value ?? 1,
                    Unit = cmbVariantUnit?.SelectedItem?.ToString() ?? "g"
                };
                currentVariants.Add(newVariant);
            }

            RefreshVariantGrid();

            // Clear inputs
            txtVariantName.Text = "";
            nudVariantQty.Value = 1;
        }

        private void RefreshVariantGrid()
        {
            if (dgvPackagingVariants == null) return;
            dgvPackagingVariants.Rows.Clear();
            foreach (var v in currentVariants)
            {
                dgvPackagingVariants.Rows.Add(v.VariantName, v.Quantity, v.Unit); 
            }
        }

        private void LoadIngredientLibrary()
        {
            if (dgvIngredientLibrary == null) return;
            dgvIngredientLibrary.Rows.Clear();

            var ingredients = dbService.GetAllIngredients().OrderBy(i => i.Name).ToList();
            var inventory = dbService.GetAllInventory();
            string searchText = txtSearchIngredient?.Text?.ToLower() ?? "";
            string filterText = cmbInventoryFilter?.SelectedItem?.ToString() ?? "All Items";

            foreach (var ingredient in ingredients)
            {
                if (!string.IsNullOrEmpty(searchText) && !ingredient.Name.ToLower().Contains(searchText)) continue;

                // Apply the dropdown filter
                if (filterText == "Ingredients" && ingredient.ItemType == "Material") continue;
                if (filterText == "Materials" && ingredient.ItemType != "Material") continue;

                var ingredientInventory = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                decimal currentStock = ingredientInventory?.Quantity ?? 0;
                string stockDisplay = $"{currentStock:F1} {ingredient.Unit ?? "g"}";

                decimal lowStockThreshold = ingredient.MinimumStock * 0.5m;
                string statusText;

                if (!ingredient.IsActive) statusText = "Inactive";
                else if (currentStock <= 0) statusText = "Out of Stock";
                else if (currentStock <= lowStockThreshold) statusText = "Low Stock";
                else statusText = "In Stock";

                // ▼▼▼ APPLY THE NEW CLICK FILTERS ▼▼▼
                if (currentStockFilter == "Low" && statusText != "Low Stock") continue;
                if (currentStockFilter == "Out" && statusText != "Out of Stock") continue;
                // ▲▲▲ END OF FILTERS ▲▲▲

                int rowIndex = dgvIngredientLibrary.Rows.Add(
                    ingredient.Name,
                    ingredient.ItemType ?? "Ingredient",
                    ingredient.Unit ?? "g",
                    ingredient.MinimumStock,
                    stockDisplay,
                    statusText
                );

                if (rowIndex >= 0)
                {
                    // Color the Type column
                    var typeCell = dgvIngredientLibrary.Rows[rowIndex].Cells["Type"];
                    typeCell.Style.ForeColor = typeCell.Value?.ToString() == "Material" ? DeepSeekInfo : DeepSeekTextMuted;

                    if (currentStock <= 0)
                    {
                        dgvIngredientLibrary.Rows[rowIndex].Cells["StockLeft"].Style.ForeColor = DeepSeekDanger;
                        dgvIngredientLibrary.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekDanger;
                    }
                    else if (currentStock <= lowStockThreshold)
                    {
                        dgvIngredientLibrary.Rows[rowIndex].Cells["StockLeft"].Style.ForeColor = DeepSeekWarning;
                        dgvIngredientLibrary.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekWarning;
                    }
                    else
                    {
                        dgvIngredientLibrary.Rows[rowIndex].Cells["StockLeft"].Style.ForeColor = DeepSeekSuccess;
                        dgvIngredientLibrary.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekSuccess;
                    }

                    if (statusText == "Inactive")
                    {
                        dgvIngredientLibrary.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekTextMuted;
                    }
                }
            }
        }

        private void TxtSearchIngredient_TextChanged(object sender, EventArgs e) => LoadIngredientLibrary();

        private void DgvIngredientLibrary_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIngredientLibrary?.CurrentRow == null) return;

            // Instead of using ID column, get the ingredient by name
            string ingredientName = dgvIngredientLibrary.CurrentRow.Cells["Name"].Value?.ToString();
            if (!string.IsNullOrEmpty(ingredientName))
            {
                var ingredient = dbService.GetAllIngredients().FirstOrDefault(i => i.Name == ingredientName);
                if (ingredient != null && lblSelectedIngredient != null)
                {
                    lblSelectedIngredient.Text = $"{ingredient.Name} ({ingredient.Unit})";
                    selectedIngredientId = ingredient.Id;
                }
            }
        }

        private void BtnApplyAdjustment_Click(object sender, EventArgs e)
        {
            if (!selectedIngredientId.HasValue)
            {
                MessageBox.Show("Please select an ingredient first.", "No Ingredient Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal adjustAmount = nudAdjustQuantity?.Value ?? 0;
            bool isAdd = cmbAdjustOperation?.SelectedIndex == 0;

            try
            {
                var inventory = dbService.GetInventoryForIngredient(selectedIngredientId.Value);
                if (inventory != null)
                {
                    if (isAdd)
                    {
                        dbService.AdjustInventory(inventory.Id, adjustAmount);
                        MessageBox.Show($"Added {adjustAmount} to inventory.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // ▼▼▼ BLOCK NEGATIVE STOCK ▼▼▼
                        if (inventory.Quantity < adjustAmount)
                        {
                            MessageBox.Show($"Cannot subtract {adjustAmount} because only {inventory.Quantity} is available.\n\nStock cannot go below zero.",
                                "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return; // Stop execution here so it doesn't subtract
                        }

                        dbService.AdjustInventory(inventory.Id, -adjustAmount);
                        MessageBox.Show($"Subtracted {adjustAmount} from inventory.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // ▲▲▲ END OF FIX ▲▲▲
                    }
                    LoadIngredientLibrary();
                }
                else
                {
                    MessageBox.Show("No inventory record found for this ingredient.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adjusting inventory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddIngredientLib_Click(object sender, EventArgs e)
        {
            ClearIngredientForm();
            selectedIngredientId = null;
            btnDeleteIngredient!.Visible = false;
            pnlIngredientForm!.Visible = true;

            // Force the form to snap to the bottom immediately
            pnlIngredientForm.Location = new Point(30, pnlContent.Height - pnlIngredientForm.Height - 15);
            pnlStockAdjustment.Location = new Point(30, pnlIngredientForm.Location.Y - pnlStockAdjustment.Height - 15);

            txtIngredientName!.Focus();
        }
        private void BtnEditSelectedIngredient_Click(object sender, EventArgs e)
        {
            // 1. Check if selection exists
            if (dgvIngredientLibrary?.CurrentRow == null)
            {
                MessageBox.Show("Please select an item to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Check if the form panel exists (CRITICAL FIX)
            if (pnlIngredientForm == null || txtIngredientName == null)
            {
                MessageBox.Show("The edit form is not initialized. Please click 'Inventory' in the sidebar again to reload the screen.", "UI Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ingredientName = dgvIngredientLibrary.CurrentRow.Cells["Name"].Value?.ToString();
            if (string.IsNullOrEmpty(ingredientName)) return;

            var ingredient = dbService.GetAllIngredients().FirstOrDefault(i => i.Name == ingredientName);

            if (ingredient != null)
            {

                selectedIngredientId = ingredient.Id;
                txtIngredientName.Text = ingredient.Name;
                editingVariantIndex = null;
                if (btnAddVariant != null) { btnAddVariant.Text = "+ Add"; btnAddVariant.BackColor = DeepSeekInfo; }

                // Safe assignment with null checks
                if (cmbIngredientUnit != null) cmbIngredientUnit.SelectedItem = ingredient.Unit ?? "g";
                if (cmbItemType != null) cmbItemType.SelectedItem = ingredient.ItemType ?? "Ingredient";
                if (cmbVariantUnit != null && ingredient.Unit != null)
                {
                    cmbVariantUnit.SelectedItem = ingredient.Unit;
                }
                if (nudMinimumStock != null) nudMinimumStock.Value = ingredient.MinimumStock;
                if (chkIngredientActive != null) chkIngredientActive.Checked = ingredient.IsActive;
                if (nudReorderPoint != null) nudReorderPoint.Value = ingredient.ReorderPoint;

                if (btnDeleteIngredient != null) btnDeleteIngredient.Visible = true;

                // Show the form
                pnlIngredientForm.Visible = true;
                pnlIngredientForm.BringToFront();

                // 3. Load Variants safely
                currentVariants = new List<PackagingVariant>();
                try
                {
                    using (var context = new POSDbContext())
                    {
                        var variants = context.PackagingVariants.Where(pv => pv.IngredientId == ingredient.Id).ToList();
                        if (variants != null)
                        {
                            currentVariants.AddRange(variants);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading variants: {ex.Message}");
                }

                // 4. Refresh grid safely
                if (dgvPackagingVariants != null)
                {
                    RefreshVariantGrid();
                }

                // 5. Snap form to bottom safely
                pnlIngredientForm.Location = new Point(30, pnlContent.Height - pnlIngredientForm.Height - 15);
                if (pnlStockAdjustment != null)
                {
                    pnlStockAdjustment.Location = new Point(30, pnlIngredientForm.Location.Y - pnlStockAdjustment.Height - 15);
                }
            }
        }

        private void SetBoxControlsEnabled(GroupBox boxSettings, bool enabled)
        {
            if (boxSettings == null) return;

            var lblBoxQty = boxSettings.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Box contains:");
            var nudBoxQuantity = boxSettings.Controls.OfType<NumericUpDown>().FirstOrDefault();
            var lblBoxUnit = boxSettings.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "units per");
            var cmbBoxUnit = boxSettings.Controls.OfType<ComboBox>().FirstOrDefault();
            var lblBoxName = boxSettings.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Called:");
            var txtBoxDisplayName = boxSettings.Controls.OfType<TextBox>().FirstOrDefault();

            if (lblBoxQty != null) lblBoxQty.Enabled = enabled;
            if (nudBoxQuantity != null) nudBoxQuantity.Enabled = enabled;
            if (lblBoxUnit != null) lblBoxUnit.Enabled = enabled;
            if (cmbBoxUnit != null) cmbBoxUnit.Enabled = enabled;
            if (lblBoxName != null) lblBoxName.Enabled = enabled;
            if (txtBoxDisplayName != null) txtBoxDisplayName.Enabled = enabled;
        }

        private void BtnToggleSelectedIngredient_Click(object sender, EventArgs e)
        {
            if (dgvIngredientLibrary?.CurrentRow == null) return;

            string ingredientName = dgvIngredientLibrary.CurrentRow.Cells["Name"].Value?.ToString();
            if (string.IsNullOrEmpty(ingredientName)) return;

            var ingredient = dbService.GetAllIngredients().FirstOrDefault(i => i.Name == ingredientName);
            if (ingredient != null)
            {
                ingredient.IsActive = !ingredient.IsActive;
                dbService.UpdateIngredient(ingredient);
                LoadIngredientLibrary();
            }
        }

        private void BtnDeleteIngredient_Click(object sender, EventArgs e)
        {
            if (!selectedIngredientId.HasValue) return;
            DialogResult result = MessageBox.Show("Are you sure you want to delete this ingredient? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try { dbService.DeleteIngredient(selectedIngredientId.Value); MessageBox.Show("Ingredient deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); pnlIngredientForm!.Visible = false; ClearIngredientForm(); LoadIngredientLibrary(); LoadIngredientCombo(); }
                catch (Exception ex) { MessageBox.Show($"Cannot delete ingredient: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void BtnSaveIngredient_Click(object sender, EventArgs e)
        {
            if (txtIngredientName == null || cmbIngredientUnit == null || nudMinimumStock == null) return;

            string ingredientName = txtIngredientName.Text.Trim();

            if (string.IsNullOrWhiteSpace(ingredientName))
            {
                MessageBox.Show("Ingredient name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ▼▼▼ ADD THIS VALIDATION ▼▼▼
            var existingIngredient = dbService.GetIngredientByName(ingredientName);
            if (existingIngredient != null && existingIngredient.Id != (selectedIngredientId ?? 0))
            {
                MessageBox.Show($"An item named '{ingredientName}' already exists.\n\nPlease use a different name or edit the existing item.",
                    "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // ▲▲▲ END OF VALIDATION ▲▲▲

            var ingredient = selectedIngredientId.HasValue ? dbService.GetIngredientById(selectedIngredientId.Value) : new Ingredient();
            if (ingredient == null) return;

            ingredient.Name = ingredientName;
            ingredient.Unit = cmbIngredientUnit.SelectedItem.ToString();
            ingredient.MinimumStock = (int)nudMinimumStock.Value;
            ingredient.ReorderPoint = nudReorderPoint?.Value ?? ingredient.MinimumStock;
            ingredient.IsActive = chkIngredientActive?.Checked ?? true;
            ingredient.ItemType = cmbItemType?.SelectedItem?.ToString() ?? "Ingredient";

            try
            {
                string selectedType = cmbItemType?.SelectedItem?.ToString() ?? "Ingredient";
                if (selectedIngredientId.HasValue)
                {
                    dbService.UpdateIngredient(ingredient);
                }
                else
                {
                    dbService.AddIngredient(ingredient);
                }

                // Save Packaging Variants
                using (var context = new POSDbContext())
                {
                    // Delete existing variants for this ingredient
                    var existing = context.PackagingVariants.Where(pv => pv.IngredientId == ingredient.Id);
                    context.PackagingVariants.RemoveRange(existing);
                    context.SaveChanges();

                    // Insert new ones
                    foreach (var v in currentVariants)
                    {
                        v.IngredientId = ingredient.Id;
                        context.PackagingVariants.Add(v);
                    }
                    context.SaveChanges();
                }

                MessageBox.Show("Ingredient saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            pnlIngredientForm!.Visible = false;
            ClearIngredientForm();
            LoadIngredientLibrary();
            LoadIngredientCombo();
        }

        private void ClearIngredientForm()
        {
            if (txtIngredientName != null) txtIngredientName.Text = "";
            if (cmbIngredientUnit != null && cmbIngredientUnit.Items.Count > 0) cmbIngredientUnit.SelectedIndex = 0;
            if (nudMinimumStock != null) nudMinimumStock.Value = 10;
            if (nudReorderPoint != null) nudReorderPoint.Value = 10;
            if (chkIngredientActive != null) chkIngredientActive.Checked = true;
            if (tcIngredientFormTabs != null) tcIngredientFormTabs.SelectedIndex = 0;

            currentVariants = new List<PackagingVariant>();
            RefreshVariantGrid();

            selectedIngredientId = null;
            if (lblSelectedIngredient != null)
            {
                lblSelectedIngredient.Text = "None selected";
            }
        }

        private void BtnReorderIngredient_Click(object sender, EventArgs e)
        {
            if (dgvIngredientLibrary?.CurrentRow == null)
            {
                MessageBox.Show("Please select an ingredient to reorder.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ingredientName = dgvIngredientLibrary.CurrentRow.Cells["Name"].Value?.ToString();
            if (string.IsNullOrEmpty(ingredientName)) return;

            var ingredient = dbService.GetAllIngredients().FirstOrDefault(i => i.Name == ingredientName);

            if (ingredient == null)
            {
                MessageBox.Show("Ingredient not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Find suppliers that supply this ingredient
            var suppliers = dbService.GetAllSuppliers();
            var suppliersForIngredient = new List<Supplier>();

            foreach (var supplier in suppliers)
            {
                var assignedIngredients = dbService.GetSupplierIngredients(supplier.Id);
                if (assignedIngredients.Contains(ingredient.Id))
                {
                    suppliersForIngredient.Add(supplier);
                }
            }

            if (suppliersForIngredient.Count == 0)
            {
                DialogResult result = MessageBox.Show(
                    $"No suppliers found for '{ingredient.Name}'.\n\nWould you like to assign a supplier to this ingredient now?",
                    "No Suppliers", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Show a quick dialog to pick a supplier
                    using (Form assignDialog = new Form())
                    {
                        assignDialog.Text = $"Assign Supplier to {ingredient.Name}";
                        assignDialog.Size = new Size(400, 250);
                        assignDialog.StartPosition = FormStartPosition.CenterParent;
                        assignDialog.BackColor = DeepSeekSurface;
                        assignDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                        assignDialog.MaximizeBox = false;
                        assignDialog.MinimizeBox = false;

                        Label lblInstruction = new Label
                        {
                            Text = "Select a supplier to link with this ingredient:",
                            Location = new Point(20, 20),
                            Size = new Size(340, 25),
                            ForeColor = DeepSeekText,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold)
                        };

                        ComboBox cmbAllSuppliers = new ComboBox
                        {
                            Location = new Point(20, 55),
                            Size = new Size(340, 30),
                            DropDownStyle = ComboBoxStyle.DropDownList,
                            BackColor = DeepSeekBg,
                            ForeColor = DeepSeekText,
                            Font = new Font("Segoe UI", 11)
                        };

                        var activeSuppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList();
                        foreach (var s in activeSuppliers) cmbAllSuppliers.Items.Add(s);
                        cmbAllSuppliers.DisplayMember = "Name";
                        if (cmbAllSuppliers.Items.Count > 0) cmbAllSuppliers.SelectedIndex = 0;

                        Button btnAssign = new Button
                        {
                            Text = "Assign & Order",
                            Location = new Point(20, 110),
                            Size = new Size(160, 40),
                            BackColor = DeepSeekSuccess,
                            ForeColor = DeepSeekText,
                            FlatStyle = FlatStyle.Flat,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold),
                            DialogResult = DialogResult.OK
                        };

                        Button btnCancel = new Button
                        {
                            Text = "Cancel",
                            Location = new Point(200, 110),
                            Size = new Size(160, 40),
                            BackColor = DeepSeekDanger,
                            ForeColor = DeepSeekText,
                            FlatStyle = FlatStyle.Flat,
                            Font = new Font("Segoe UI", 10, FontStyle.Bold),
                            DialogResult = DialogResult.Cancel
                        };

                        assignDialog.Controls.AddRange(new Control[] { lblInstruction, cmbAllSuppliers, btnAssign, btnCancel });

                        if (assignDialog.ShowDialog() == DialogResult.OK && cmbAllSuppliers.SelectedItem is Supplier selectedSupplier)
                        {
                            try
                            {
                                // Link the ingredient to the chosen supplier
                                var existingIngs = dbService.GetSupplierIngredients(selectedSupplier.Id);
                                if (!existingIngs.Contains(ingredient.Id))
                                {
                                    existingIngs.Add(ingredient.Id);
                                    dbService.SaveSupplierIngredients(selectedSupplier.Id, existingIngs);
                                }

                                // Immediately jump to the Purchase Order screen
                                GoToSupplierPurchaseOrder(selectedSupplier.Id, ingredient.Id);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error assigning supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                return;
            }

            // Show supplier selection dialog
            using (Form supplierDialog = new Form())
            {
                supplierDialog.Text = $"Select Supplier for {ingredient.Name}";
                supplierDialog.Size = new Size(400, 350);
                supplierDialog.StartPosition = FormStartPosition.CenterParent;
                supplierDialog.BackColor = DeepSeekSurface;
                supplierDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                supplierDialog.MaximizeBox = false;
                supplierDialog.MinimizeBox = false;

                Label lblInstruction = new Label
                {
                    Text = $"Select a supplier to order {ingredient.Name}:",
                    Location = new Point(20, 20),
                    Size = new Size(360, 30),
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = DeepSeekText
                };

                ListBox lstSuppliers = new ListBox
                {
                    Location = new Point(20, 60),
                    Size = new Size(340, 150),
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText,
                    Font = new Font("Segoe UI", 11),
                    BorderStyle = BorderStyle.FixedSingle
                };

                foreach (var supplier in suppliersForIngredient)
                {
                    lstSuppliers.Items.Add(supplier);
                    lstSuppliers.DisplayMember = "Name";
                }
                lstSuppliers.SelectedIndex = 0;

                Label lblCurrentStock = new Label
                {
                    Text = $"Current Stock: {GetCurrentStockDisplay(ingredient.Id)}",
                    Location = new Point(20, 225),
                    Size = new Size(360, 25),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = DeepSeekTextMuted
                };

                Button btnProceed = new Button
                {
                    Text = "Create Purchase Order",
                    Location = new Point(20, 260),
                    Size = new Size(160, 35),
                    BackColor = DeepSeekSuccess,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(195, 260),
                    Size = new Size(100, 35),
                    BackColor = DeepSeekDanger,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };

                supplierDialog.Controls.AddRange(new Control[] {
            lblInstruction, lstSuppliers, lblCurrentStock, btnProceed, btnCancel
        });

                if (supplierDialog.ShowDialog() == DialogResult.OK && lstSuppliers.SelectedItem != null)
                {
                    var selectedSupplier = lstSuppliers.SelectedItem as Supplier;
                    if (selectedSupplier != null)
                    {
                        GoToSupplierPurchaseOrder(selectedSupplier.Id, ingredient.Id);
                    }
                }
            }
        }

        private string GetCurrentStockDisplay(int ingredientId)
        {
            var inventory = dbService.GetInventoryForIngredient(ingredientId);
            var ingredient = dbService.GetIngredientById(ingredientId);
            if (inventory != null && ingredient != null)
            {
                return $"{inventory.Quantity:F1} {ingredient.Unit}";
            }
            return "0";
        }

        private void GoToSupplierPurchaseOrder(int supplierId, int ingredientId, decimal? prefillQty = null)
        {
            // Switch to Supplier Management page
            ShowSupplierManagement();

            // Select the Create Purchase Order tab (index 2)
            if (tcSupplier != null && tcSupplier.TabPages.Count > 2)
            {
                tcSupplier.SelectedIndex = 2;

                // Small delay to allow the tab to render
                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                timer.Interval = 100;
                timer.Tick += (s, e) =>
                {
                    timer.Stop();

                    // Select the supplier in the dropdown
                    if (cmbSupplierSelect != null)
                    {
                        foreach (Supplier supplier in cmbSupplierSelect.Items)
                        {
                            if (supplier.Id == supplierId)
                            {
                                cmbSupplierSelect.SelectedItem = supplier;
                                break;
                            }
                        }
                    }

                    // Select the ingredient in the grid (set CurrentCell so CurrentRow resolves)
                    if (dgvIngredientsForOrder != null)
                    {
                        foreach (DataGridViewRow row in dgvIngredientsForOrder.Rows)
                        {
                            if (row.Cells["Id"].Value != null && Convert.ToInt32(row.Cells["Id"].Value) == ingredientId)
                            {
                                dgvIngredientsForOrder.ClearSelection();

                                // Set CurrentCell — this is what actually makes CurrentRow work
                                // Use the first visible, non-readonly column so the cell is valid to focus
                                var targetColumn = dgvIngredientsForOrder.Columns
                                    .Cast<DataGridViewColumn>()
                                    .FirstOrDefault(c => c.Visible && !c.ReadOnly)
                                    ?? dgvIngredientsForOrder.Columns[0];

                                dgvIngredientsForOrder.CurrentCell = row.Cells[targetColumn.Index];
                                row.Selected = true;

                                // Scroll into view
                                try
                                {
                                    dgvIngredientsForOrder.FirstDisplayedScrollingRowIndex = row.Index;
                                }
                                catch { /* ignore if already visible */ }

                                break;
                            }
                        }
                    }

                    // Focus on quantity field
                    if (nudOrderQuantity != null)
                    {
                        nudOrderQuantity.Focus();
                        nudOrderQuantity.Select(0, nudOrderQuantity.Text.Length);
                    }

                    if (prefillQty.HasValue && nudOrderQuantity != null)
                    {
                        nudOrderQuantity.Value = Math.Min(prefillQty.Value, nudOrderQuantity.Maximum);
                    }

                    MessageBox.Show($"Ready to create purchase order for the selected ingredient.\n\nSet the quantity and click 'Add to Order'.",
                        "Supplier Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);

                };
                timer.Start();
            }
        }

        #endregion

        private void RefreshIngredientsGrid()
        {
            if (dgvProductIngredients == null || currentProductIngredients == null) return;

            bool hasSizes = selectedProduct?.HasSizes ?? false;

            // Toggle columns based on HasSizes
            if (dgvProductIngredients.Columns.Count > 0)
            {
                dgvProductIngredients.Columns["QuantityMedium"].Visible = hasSizes;
                dgvProductIngredients.Columns["QuantityLarge"].Visible = hasSizes;
            }

            dgvProductIngredients.Rows.Clear();

            foreach (var pi in currentProductIngredients)
            {
                if (pi.Ingredient == null && pi.IngredientId > 0)
                    pi.Ingredient = dbService.GetIngredientById(pi.IngredientId);

                if (pi.Ingredient != null)
                {
                    string smallQty, mediumQty, largeQty;

                    if (hasSizes)
                    {
                        smallQty = (pi.QuantitySmall ?? pi.Quantity).ToString("F2");
                        mediumQty = (pi.QuantityMedium ?? pi.Quantity).ToString("F2");
                        largeQty = (pi.QuantityLarge ?? pi.Quantity).ToString("F2");
                    }
                    else
                    {
                        smallQty = pi.Quantity.ToString("F2");
                        mediumQty = "-";
                        largeQty = "-";
                    }

                    int rowIndex = dgvProductIngredients.Rows.Add(
                        pi.Ingredient.Name,
                        pi.Ingredient.Unit ?? "g",
                        smallQty,
                        mediumQty,
                        largeQty
                    );

                    dgvProductIngredients.Rows[rowIndex].Tag = pi;
                }
            }

            UpdateCostSummary();
        }

        private void UpdateCostSummary()
        {
            return;
        }

        private void BtnSetIngredient_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                MessageBox.Show("Please select a product first.", "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbIngredient?.SelectedItem == null)
            {
                MessageBox.Show("Please select an ingredient from the dropdown or click an ingredient in the list.",
                    "No Ingredient Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedIngredient = cmbIngredient.SelectedItem as Ingredient;
            if (selectedIngredient == null) return;

            bool hasSizes = selectedProduct?.HasSizes ?? false;

            decimal smallQty = nudSmallQty?.Value ?? 0;
            decimal mediumQty = nudMediumQty?.Value ?? 0;
            decimal largeQty = nudLargeQty?.Value ?? 0;
            decimal singleQty = smallQty;

            // Auto-detect required size for Cups
            string? requiredSize = null;
            if (selectedIngredient.Name.Contains("Small Cup", StringComparison.OrdinalIgnoreCase)) requiredSize = "Small";
            else if (selectedIngredient.Name.Contains("Medium Cup", StringComparison.OrdinalIgnoreCase)) requiredSize = "Medium";
            else if (selectedIngredient.Name.Contains("Large Cup", StringComparison.OrdinalIgnoreCase)) requiredSize = "Large";

            var existingIngredient = currentProductIngredients?.FirstOrDefault(pi => pi.IngredientId == selectedIngredient.Id);

            if (existingIngredient != null)
            {
                existingIngredient.RequiredSize = requiredSize;

                if (hasSizes)
                {
                    existingIngredient.QuantitySmall = smallQty;
                    existingIngredient.QuantityMedium = mediumQty;
                    existingIngredient.QuantityLarge = largeQty;
                    existingIngredient.Quantity = smallQty > 0 ? smallQty : (mediumQty > 0 ? mediumQty : largeQty);
                }
                else
                {
                    existingIngredient.Quantity = singleQty;
                    existingIngredient.QuantitySmall = null;
                    existingIngredient.QuantityMedium = null;
                    existingIngredient.QuantityLarge = null;
                }
            }
            else
            {
                var newIngredient = new ProductIngredient
                {
                    ProductId = selectedProductId.Value,
                    IngredientId = selectedIngredient.Id,
                    Ingredient = selectedIngredient,
                    RequiredSize = requiredSize
                };

                if (hasSizes)
                {
                    newIngredient.QuantitySmall = smallQty;
                    newIngredient.QuantityMedium = mediumQty;
                    newIngredient.QuantityLarge = largeQty;
                    newIngredient.Quantity = smallQty > 0 ? smallQty : (mediumQty > 0 ? mediumQty : largeQty);
                }
                else
                {
                    newIngredient.Quantity = singleQty;
                }

                if (currentProductIngredients == null)
                    currentProductIngredients = new List<ProductIngredient>();

                currentProductIngredients.Add(newIngredient);
            }

            RefreshIngredientsGrid();
            UpdateCostSummary();

            if (nudSmallQty != null) nudSmallQty.Value = 0;
            if (nudMediumQty != null) nudMediumQty.Value = 0;
            if (nudLargeQty != null) nudLargeQty.Value = 0;
        }



        private void DgvProductIngredients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header clicks
            if (e.RowIndex < 0) return;

            var row = dgvProductIngredients?.Rows[e.RowIndex];
            if (row == null) return;

            string ingredientName = row.Cells["Ingredient"].Value?.ToString();
            if (string.IsNullOrEmpty(ingredientName)) return;

            // Find the ingredient in our master list
            var selectedIngredient = allIngredientsList?.FirstOrDefault(i => i.Name == ingredientName);
            if (selectedIngredient == null) return;

            // ▼▼▼ FIX: Set SelectedItem directly instead of modifying Text ▼▼▼
            cmbIngredient.SelectedItem = selectedIngredient;
            // ▲▲▲ END OF FIX ▲▲▲

            var pi = currentProductIngredients?.FirstOrDefault(p => p.IngredientId == selectedIngredient.Id);
            bool hasSizes = selectedProduct?.HasSizes ?? false;

            if (pi != null)
            {
                if (hasSizes)
                {
                    if (nudSmallQty != null) nudSmallQty.Value = pi.QuantitySmall ?? 0;
                    if (nudMediumQty != null) nudMediumQty.Value = pi.QuantityMedium ?? 0;
                    if (nudLargeQty != null) nudLargeQty.Value = pi.QuantityLarge ?? 0;
                }
                else
                {
                    if (nudSmallQty != null) nudSmallQty.Value = pi.Quantity;
                }

                var lblSelectedUnit = pnlIngredientPanel?.Controls
                    .OfType<Label>()
                    .FirstOrDefault(l => l.Name == "lblSelectedUnit");
                if (lblSelectedUnit != null)
                {
                    lblSelectedUnit.Text = selectedIngredient.Unit ?? "g";
                }

                dgvProductIngredients.ClearSelection();
                dgvProductIngredients.Rows[e.RowIndex].Selected = true;
            }
            else
            {
                if (nudSmallQty != null) nudSmallQty.Value = 0;
                if (nudMediumQty != null) nudMediumQty.Value = 0;
                if (nudLargeQty != null) nudLargeQty.Value = 0;

                var lblSelectedUnit = pnlIngredientPanel?.Controls
                    .OfType<Label>()
                    .FirstOrDefault(l => l.Name == "lblSelectedUnit");
                if (lblSelectedUnit != null)
                {
                    lblSelectedUnit.Text = selectedIngredient.Unit ?? "g";
                }
            }
        }
        private void BtnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if (dgvProductIngredients?.CurrentRow == null || currentProductIngredients == null) return;
            int index = dgvProductIngredients.CurrentRow.Index;
            if (index >= 0 && index < currentProductIngredients.Count)
            {
                currentProductIngredients.RemoveAt(index);
                RefreshIngredientsGrid();
                UpdateCostSummary();
            }
        }

        private void BtnClearIngredients_Click(object sender, EventArgs e)
        {
            if (currentProductIngredients == null) return;
            DialogResult result = MessageBox.Show("Are you sure you want to clear all ingredients for this product?", "Clear All Ingredients", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                currentProductIngredients.Clear();
                RefreshIngredientsGrid();
                UpdateCostSummary();
            }
        }

        private void BtnSaveIngredients_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null) return;
            try
            {
                int savedCount = dbService.SaveProductIngredients(selectedProductId.Value, currentProductIngredients ?? new List<ProductIngredient>());
                MessageBox.Show($"Saved {savedCount} ingredients for product.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving ingredients: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearIngredientSelection()
        {
            selectedProductId = null;
            selectedProduct = null;
            currentProductIngredients = new List<ProductIngredient>();
            RefreshIngredientsGrid();
            UpdateCostSummary();
        }


        #region Staff Helper Methods

        private string GenerateUsername(string firstName, string lastName)
        {
            // Clean the names (remove special characters, convert to lowercase)
            string cleanFirstName = System.Text.RegularExpressions.Regex.Replace(firstName.Trim(), @"[^a-zA-Z]", "");
            string cleanLastName = System.Text.RegularExpressions.Regex.Replace(lastName.Trim(), @"[^a-zA-Z]", "");

            // Generate base username: firstname.lastname
            string baseUsername = $"{cleanFirstName.ToLower()}.{cleanLastName.ToLower()}";

            // Check if username already exists
            string username = baseUsername;
            int counter = 1;

            while (dbService.GetUserByUsername(username) != null)
            {
                username = $"{baseUsername}{counter}";
                counter++;
            }

            return username;
        }

        private string GeneratePassword(string firstName, string lastName)
        {
            // Clean the names
            string cleanFirstName = System.Text.RegularExpressions.Regex.Replace(firstName.Trim(), @"[^a-zA-Z]", "");
            string cleanLastName = System.Text.RegularExpressions.Regex.Replace(lastName.Trim(), @"[^a-zA-Z]", "");

            // Generate password: First letter of first name + last name + random numbers
            string firstInitial = cleanFirstName.Length > 0 ? cleanFirstName.Substring(0, 1).ToUpper() : "X";
            string lastNameLower = cleanLastName.ToLower();

            // Generate random 4-digit number
            Random random = new Random();
            int randomNum = random.Next(1000, 9999);

            string password = $"{firstInitial}{lastNameLower}{randomNum}";

            // Ensure password meets minimum length (at least 6 characters)
            if (password.Length < 6)
            {
                password = password + randomNum.ToString();
            }

            return password;
        }

        #endregion

        #region Staff Management

        private void ShowStaffManagement()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();

            Label lblTitle = new Label
            {
                Text = "Staff Management",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            Panel pnlStats = new Panel
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, 100),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlStats.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlStats.Width - 1, pnlStats.Height - 1);
                }
            };

            var staff = dbService.GetAllStaff();
            int totalStaff = staff.Count;
            int activeStaff = staff.Count(s => s.IsActive);
            int inactiveStaff = totalStaff - activeStaff;

            Label lblTotalStaff = new Label { Text = $"Total Staff: {totalStaff}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(30, 35), AutoSize = true };
            Label lblActiveStaff = new Label { Text = $"Active: {activeStaff}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekSuccess, Location = new Point(300, 35), AutoSize = true };
            Label lblInactiveStaff = new Label { Text = $"Inactive: {inactiveStaff}", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekDanger, Location = new Point(500, 35), AutoSize = true };

            pnlStats.Controls.AddRange(new Control[] { lblTotalStaff, lblActiveStaff, lblInactiveStaff });

            Panel pnlSearch = new Panel
            {
                Location = new Point(30, 180),
                Size = new Size(pnlContent.Width - 60, 50),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtSearchStaff = new TextBox
            {
                Location = new Point(0, 8),
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Search staff by name, role...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchStaff.TextChanged += TxtSearchStaff_TextChanged!;

            Button btnAddStaff = new Button
            {
                Text = "+ Add New Staff",
                Location = new Point(370, 8),
                Size = new Size(160, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddStaff.Click += BtnAddStaff_Click!;

            Button btnEditStaff = new Button
            {
                Text = "Edit Selected",
                Location = new Point(550, 8),
                Size = new Size(120, 35),
                BackColor = DeepSeekAccent,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnEditStaff.Click += BtnEditSelectedStaff_Click!;

            Button btnToggleStaff = new Button
            {
                Text = "Toggle Status",
                Location = new Point(690, 8),
                Size = new Size(120, 35),
                BackColor = DeepSeekWarning,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnToggleStaff.Click += BtnToggleSelectedStaff_Click!;

            Button btnResetStaffPwd = new Button
            {
                Text = "Reset Password",
                Location = new Point(830, 8),
                Size = new Size(130, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnResetStaffPwd.Click += BtnResetSelectedStaffPassword_Click!;

            Button btnDeleteStaff = new Button
            {
                Text = "Delete Staff",
                Location = new Point(970, 8),
                Size = new Size(120, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnDeleteStaff.Click += BtnDeleteStaff_Click!;

            pnlSearch.Controls.AddRange(new Control[] {
        txtSearchStaff, btnAddStaff, btnEditStaff, btnToggleStaff, btnResetStaffPwd, btnDeleteStaff
    });

            dgvStaff = CreateDataGridView(new Point(30, 240), new Size(pnlContent.Width - 60, 300));
            dgvStaff.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvStaff.CellClick += DgvStaff_CellClick!;
            dgvStaff.CellDoubleClick += DgvStaff_CellDoubleClick!;

            dgvStaff.Columns.Add("Id", "ID");
            dgvStaff.Columns.Add("Name", "Full Name");
            dgvStaff.Columns.Add("Username", "Username");
            dgvStaff.Columns.Add("Role", "Role");
            dgvStaff.Columns.Add("Contact", "Contact");
            dgvStaff.Columns.Add("Status", "Status");

            // Add context menu for restore option
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.BackColor = DeepSeekSurface;
            contextMenu.ForeColor = DeepSeekText;

            ToolStripMenuItem restoreItem = new ToolStripMenuItem("Restore Staff");
            restoreItem.ForeColor = DeepSeekSuccess;
            restoreItem.Click += (s, e) =>
            {
                if (dgvStaff?.CurrentRow == null) return;

                int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells["Id"].Value);
                string staffName = dgvStaff.CurrentRow.Cells["Name"].Value?.ToString() ?? "Unknown";
                string staffStatus = dgvStaff.CurrentRow.Cells["Status"].Value?.ToString() ?? "";

                if (staffStatus != "Inactive")
                {
                    MessageBox.Show("Only inactive staff members can be restored.", "Cannot Restore",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult result = MessageBox.Show($"Restore {staffName}?", "Confirm Restore",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        dbService.RestoreStaff(staffId);
                        MessageBox.Show($"{staffName} has been restored.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStaff();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error restoring staff: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            contextMenu.Items.Add(restoreItem);
            dgvStaff.ContextMenuStrip = contextMenu;

            // Staff Form Panel
            pnlStaffForm = new Panel
            {
                Location = new Point(30, 550),
                Size = new Size(pnlContent.Width - 60, 260),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormTitle = new Label
            {
                Text = "Staff Details",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 15),
                AutoSize = true
            };

            // First Name
            Label lblFirstName = new Label
            {
                Text = "First Name*:",
                Location = new Point(15, 55),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            txtStaffName = new TextBox
            {
                Name = "txtStaffName",
                Location = new Point(130, 52),
                Size = new Size(200, 35),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter first name"
            };

            // Last Name
            Label lblLastName = new Label
            {
                Text = "Last Name*:",
                Location = new Point(350, 55),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            TextBox txtStaffLastName = new TextBox
            {
                Name = "txtStaffLastName",
                Location = new Point(460, 52),
                Size = new Size(200, 35),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter last name",
            };

            // Username
            Label lblUsername = new Label
            {
                Text = "Username:",
                Location = new Point(15, 105),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            TextBox txtStaffUsername = new TextBox
            {
                Name = "txtStaffUsername",
                Location = new Point(130, 102),
                Size = new Size(200, 35),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekAccent,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
            };

            // Password
            Label lblPassword = new Label
            {
                Text = "Password:",
                Location = new Point(350, 105),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            TextBox txtStaffPasswordDisplay = new TextBox
            {
                Location = new Point(460, 102),
                Size = new Size(200, 35),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekAccent,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Name = "txtStaffPasswordDisplay"
            };

            // Contact Number
            Label lblContact = new Label
            {
                Text = "Contact*:",
                Location = new Point(15, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            txtStaffContact = new TextBox
            {
                Name = "txtStaffContact",
                Location = new Point(130, 152),
                Size = new Size(200, 35),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Contact number",
                MaxLength = 11
            };

            txtStaffContact.KeyPress += (s, e) =>
            {
                
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // Block all other characters (letters, punctuation, etc.)
                }
            };

            // Role
            Label lblRole = new Label
            {
                Text = "Role*:",
                Location = new Point(350, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = DeepSeekTextMuted
            };
            cmbStaffRole = new ComboBox
            {
                Name = "cmbStaffRole",
                Location = new Point(460, 152),
                Size = new Size(150, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };
            cmbStaffRole.Items.AddRange(new object[] { "Cashier", "Manager", "Barista" });
            cmbStaffRole.SelectedIndex = 0;

            // Generate Username button
            Button btnGenerateUsername = new Button
            {
                Text = "🔄 Generate",
                Location = new Point(340, 102),
                Size = new Size(90, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            btnGenerateUsername.Click += (s, e) =>
            {
                string firstName = txtStaffName?.Text ?? "";
                string lastName = txtStaffLastName.Text;
                if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
                {
                    string generatedUsername = GenerateUsername(firstName, lastName);
                    txtStaffUsername.Text = generatedUsername;

                    string generatedPassword = GeneratePassword(firstName, lastName);
                    txtStaffPasswordDisplay.Text = generatedPassword;

                    MessageBox.Show($"Username: {generatedUsername}\nPassword: {generatedPassword}\n\nPlease save this information for the staff member.",
                        "Credentials Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please enter both first name and last name first.", "Missing Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // Generate Password button
            Button btnGeneratePassword = new Button
            {
                Text = "🔄 Generate Pwd",
                Location = new Point(670, 102),
                Size = new Size(100, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            btnGeneratePassword.Click += (s, e) =>
            {
                string firstName = txtStaffName?.Text ?? "";
                string lastName = txtStaffLastName.Text;
                if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
                {
                    string generatedPassword = GeneratePassword(firstName, lastName);
                    txtStaffPasswordDisplay.Text = generatedPassword;
                    MessageBox.Show($"New Password: {generatedPassword}",
                        "Password Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please enter both first name and last name first.", "Missing Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // Show/Hide Password button
            Button btnTogglePassword = new Button
            {
                Text = "👁️",
                Location = new Point(775, 102),
                Size = new Size(40, 35),
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                FlatAppearance = { BorderSize = 1, BorderColor = DeepSeekBorder },
                Cursor = Cursors.Hand
            };
            btnTogglePassword.Click += (s, e) =>
            {
                txtStaffPasswordDisplay.UseSystemPasswordChar = !txtStaffPasswordDisplay.UseSystemPasswordChar;
                btnTogglePassword.Text = txtStaffPasswordDisplay.UseSystemPasswordChar ? "👁️" : "🔒";
            };

            // Save and Cancel buttons
            btnSaveStaff = new Button
            {
                Text = "Save Staff",
                Location = new Point(15, 200),
                Size = new Size(140, 40),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnSaveStaff.Click += BtnSaveStaff_Click!;

            btnCancelStaff = new Button
            {
                Text = "Cancel",
                Location = new Point(170, 200),
                Size = new Size(120, 40),
                BackColor = DeepSeekTextMuted,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancelStaff.Click += (s, e) => { pnlStaffForm.Visible = false; ClearStaffForm(); };

            pnlStaffForm.Controls.AddRange(new Control[] {
        lblFormTitle,
        lblFirstName, txtStaffName,
        lblLastName, txtStaffLastName,
        lblUsername, txtStaffUsername, btnGenerateUsername,
        lblPassword, txtStaffPasswordDisplay, btnGeneratePassword, btnTogglePassword,
        lblContact, txtStaffContact,
        lblRole, cmbStaffRole,
        btnSaveStaff, btnCancelStaff
    });

            pnlContent.Controls.AddRange(new Control[] { lblTitle, pnlStats, pnlSearch, dgvStaff, pnlStaffForm });
            LoadStaff();

            // Handle resize
            pnlContent.Resize += (s, e) =>
            {
                pnlStats.Width = pnlContent.Width - 60;
                pnlSearch.Width = pnlContent.Width - 60;
                dgvStaff.Width = pnlContent.Width - 60;
                pnlStaffForm.Width = pnlContent.Width - 60;
            };
        }

        #endregion

        #region Staff Management Methods

        private void LoadStaff()
        {
            if (dgvStaff == null) return;
            dgvStaff.Rows.Clear();
            var staff = dbService.GetAllStaff();
            string searchText = txtSearchStaff?.Text?.ToLower() ?? "";

            foreach (var user in staff)
            {
                if (!string.IsNullOrEmpty(searchText) &&
                    !(user.FullName?.ToLower().Contains(searchText) ?? false) &&
                    !user.Username.ToLower().Contains(searchText) &&
                    !user.Role.ToLower().Contains(searchText))
                    continue;

                int rowIndex = dgvStaff.Rows.Add(
                    user.Id,
                    user.FullName ?? "N/A",
                    user.Username,
                    user.Role,
                    user.Contact ?? "N/A",
                    user.IsActive ? "Active" : "Inactive"
                );

                if (user.IsActive)
                {
                    dgvStaff.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekSuccess;
                }
                else
                {
                    dgvStaff.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekDanger;
                    // Style inactive rows with strikethrough or different color
                    dgvStaff.Rows[rowIndex].DefaultCellStyle.ForeColor = DeepSeekTextMuted;
                    dgvStaff.Rows[rowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Strikeout);
                }
            }
        }

        private void TxtSearchStaff_TextChanged(object sender, EventArgs e)
        {
            LoadStaff();
        }

        private void BtnAddStaff_Click(object sender, EventArgs e)
        {
            ClearStaffForm();
            selectedStaffId = null;

            // Clear the username and password fields for new staff
            var txtStaffUsername = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffUsername");
            var txtStaffPasswordDisplay = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffPasswordDisplay");

            if (txtStaffUsername != null) txtStaffUsername.Text = "";
            if (txtStaffPasswordDisplay != null)
            {
                txtStaffPasswordDisplay.Text = "";
                txtStaffPasswordDisplay.ReadOnly = false;
                txtStaffPasswordDisplay.UseSystemPasswordChar = false;
            }

            if (pnlStaffForm != null)
            {
                pnlStaffForm.Visible = true;
                txtStaffName?.Focus();
            }
        }

        private void BtnEditSelectedStaff_Click(object sender, EventArgs e)
        {
            if (dgvStaff?.CurrentRow == null)
            {
                MessageBox.Show("Please select a staff member to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells["Id"].Value);
            var staff = dbService.GetStaffById(staffId);

            if (staff == null)
            {
                MessageBox.Show("Staff member not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Store the selected staff ID
            selectedStaffId = staff.Id;

            // Find all the controls in pnlStaffForm
            var txtFirstName = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffName");
            var txtLastName = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffLastName");
            var txtUsername = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffUsername");
            var txtPasswordDisplay = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffPasswordDisplay");
            var txtContact = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffContact");
            var cmbRole = pnlStaffForm?.Controls.OfType<ComboBox>().FirstOrDefault(c => c.Name == "cmbStaffRole");

            // Split full name into first and last name
            string[] nameParts = staff.FullName?.Split(new[] { ' ' }, 2) ?? new[] { "", "" };
            string firstName = nameParts.Length > 0 ? nameParts[0] : "";
            string lastName = nameParts.Length > 1 ? nameParts[1] : "";

            // Populate the form
            if (txtFirstName != null) txtFirstName.Text = firstName;
            if (txtLastName != null) txtLastName.Text = lastName;
            if (txtUsername != null) txtUsername.Text = staff.Username;
            if (txtContact != null) txtContact.Text = staff.Contact ?? "";
            if (cmbRole != null) cmbRole.SelectedItem = staff.Role;

            // For password field - show placeholder and make it read-only
            if (txtPasswordDisplay != null)
            {
                txtPasswordDisplay.Text = "●●●●●●●●";
                txtPasswordDisplay.ReadOnly = true;
                txtPasswordDisplay.UseSystemPasswordChar = true;
            }

            // Show the form
            if (pnlStaffForm != null)
            {
                pnlStaffForm.Visible = true;
                pnlStaffForm.BringToFront();
            }
        }

        private void BtnToggleSelectedStaff_Click(object sender, EventArgs e)
        {
            if (dgvStaff?.CurrentRow == null) return;
            int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells["Id"].Value);
            dbService.ToggleStaffStatus(staffId);
            LoadStaff();
        }

        private void BtnResetSelectedStaffPassword_Click(object sender, EventArgs e)
        {
            if (dgvStaff?.CurrentRow == null) return;
            int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells["Id"].Value);
            var staff = dbService.GetStaffById(staffId);

            if (staff != null)
            {
                // Generate new password based on staff name
                string[] nameParts = staff.FullName?.Split(new[] { ' ' }, 2) ?? new[] { "", "" };
                string firstName = nameParts.Length > 0 ? nameParts[0] : "";
                string lastName = nameParts.Length > 1 ? nameParts[1] : "";

                string newPassword = GeneratePassword(firstName, lastName);
                dbService.ResetStaffPassword(staffId, newPassword);

                MessageBox.Show($"Password reset for {staff.FullName}!\n\nNew Password: {newPassword}\n\nPlease provide this to the staff member.",
                    "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void BtnDeleteStaff_Click(object sender, EventArgs e)
        {
            if (dgvStaff?.CurrentRow == null)
            {
                MessageBox.Show("Please select a staff member to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId = Convert.ToInt32(dgvStaff.CurrentRow.Cells["Id"].Value);
            string staffName = dgvStaff.CurrentRow.Cells["Name"].Value?.ToString() ?? "Unknown";
            string staffStatus = dgvStaff.CurrentRow.Cells["Status"].Value?.ToString() ?? "Active";

            // Check if trying to delete yourself
            if (staffId == userId)
            {
                MessageBox.Show("You cannot delete your own account.", "Cannot Delete Self",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {staffName}?\n\n" +
                $"Status: {staffStatus}\n\n" +
                "If this staff member has transaction history, they will be deactivated instead of permanently deleted.\n\n" +
                "This action cannot be undone!",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    dbService.DeleteStaff(staffId);
                    MessageBox.Show($"Staff member {staffName} has been deleted/deactivated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStaff(); // Refresh the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Delete Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: Handle cell click if needed
        }

        private void DgvStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            BtnEditSelectedStaff_Click(sender, e);
        }


        private void BtnSaveStaff_Click(object sender, EventArgs e)
        {
            // Find all the controls
            var txtStaffLastName = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffLastName");
            var txtStaffUsername = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffUsername");
            var txtStaffPasswordDisplay = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffPasswordDisplay");

            string firstName = txtStaffName?.Text?.Trim() ?? "";
            string lastName = txtStaffLastName?.Text?.Trim() ?? "";
            string username = txtStaffUsername?.Text?.Trim() ?? "";
            string contact = txtStaffContact?.Text?.Trim() ?? "";
            string role = cmbStaffRole?.SelectedItem?.ToString() ?? "Cashier";

            // Validation
            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaffName?.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaffLastName?.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Contact number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaffContact?.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStaffUsername?.Focus();
                return;
            }

            string fullName = $"{firstName} {lastName}";

            // Check if we are in EDIT mode (selectedStaffId has a value)
            if (selectedStaffId.HasValue && selectedStaffId.Value > 0)
            {
                // UPDATE existing staff
                try
                {
                    var staff = dbService.GetStaffById(selectedStaffId.Value);
                    if (staff != null)
                    {
                        staff.FullName = fullName;
                        staff.Username = username;  // ADD THIS - update username
                        staff.Contact = contact;
                        staff.Role = role;
                        staff.UpdatedAt = DateTime.Now;

                        dbService.UpdateStaff(staff);
                        MessageBox.Show($"Staff '{fullName}' updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Close form and refresh grid
                        pnlStaffForm!.Visible = false;
                        ClearStaffForm();
                        LoadStaff();
                    }
                    else
                    {
                        MessageBox.Show("Staff member not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating staff: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ADD new staff
                try
                {
                    string password = txtStaffPasswordDisplay?.Text ?? GeneratePassword(firstName, lastName);

                    var newStaff = new User
                    {
                        Username = username,
                        FullName = fullName,
                        Contact = contact,
                        Role = role,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    dbService.AddStaff(newStaff, password);
                    MessageBox.Show($"Staff '{fullName}' added successfully!\n\nUsername: {username}\nPassword: {password}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Close form and refresh grid
                    pnlStaffForm!.Visible = false;
                    ClearStaffForm();
                    LoadStaff();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding staff: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ClearStaffForm()
        {
            // Clear textboxes
            if (txtStaffName != null) txtStaffName.Text = "";

            var txtStaffLastName = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffLastName");
            if (txtStaffLastName != null) txtStaffLastName.Text = "";

            var txtStaffUsername = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffUsername");
            if (txtStaffUsername != null) txtStaffUsername.Text = "";

            var txtStaffPasswordDisplay = pnlStaffForm?.Controls.OfType<TextBox>().FirstOrDefault(c => c.Name == "txtStaffPasswordDisplay");
            if (txtStaffPasswordDisplay != null)
            {
                txtStaffPasswordDisplay.Text = "";
                txtStaffPasswordDisplay.ReadOnly = false;
                txtStaffPasswordDisplay.UseSystemPasswordChar = false;
            }

            if (txtStaffContact != null) txtStaffContact.Text = "";
            if (cmbStaffRole != null && cmbStaffRole.Items.Count > 0) cmbStaffRole.SelectedIndex = 0;

            // CRITICAL: Reset the selectedStaffId so next save knows it's a NEW staff
            selectedStaffId = null;
        }

        #endregion





        #region Supplier Management with Purchase Orders

        private void ShowSupplierManagement()
        {
            if (pnlContent == null) return;
            pnlContent.Controls.Clear();
            orderCart.Clear();
            LoadSupplierIngredientsCache();

            Label lblTitle = new Label
            {
                Text = "Supplier Management",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(30, 20),
                AutoSize = true
            };

            // Create Tab Control
            tcSupplier = new FlatTabControl
            {
                Location = new Point(30, 70),
                Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100),
                Font = new Font("Segoe UI", 11),
            };

            // Handle resize
            pnlContent.Resize += (s, e) =>
            {
                if (tcSupplier != null)
                {
                    tcSupplier.Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100);
                }
            };

            // ========== TAB 1: SUPPLIERS LIST ==========
            TabPage tpSuppliers = new TabPage("Suppliers List");
            tpSuppliers.BackColor = DeepSeekBg;
            tpSuppliers.AutoScroll = true;
            tpSuppliers.Padding = new Padding(0);

            // Stats Panel
            Panel pnlStats = new Panel
            {
                Location = new Point(15, 15),
                Size = new Size(tpSuppliers.Width - 30, 80),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlStats.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlStats.Width - 1, pnlStats.Height - 1);
                }
            };

            var allSuppliers = dbService.GetAllSuppliers();
            int totalSuppliers = allSuppliers.Count;
            int activeSuppliers = allSuppliers.Count(s => s.IsActive);
            int inactiveSuppliers = totalSuppliers - activeSuppliers;

            Label lblTotalSuppliers = new Label
            {
                Text = $"Total suppliers: {totalSuppliers}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 25),
                AutoSize = true
            };
            Label lblActiveSuppliers = new Label
            {
                Text = $"Active: {activeSuppliers}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekSuccess,
                Location = new Point(250, 25),
                AutoSize = true
            };
            Label lblInactiveSuppliers = new Label
            {
                Text = $"Inactive: {inactiveSuppliers}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = DeepSeekDanger,
                Location = new Point(420, 25),
                AutoSize = true
            };

            pnlStats.Controls.AddRange(new Control[] { lblTotalSuppliers, lblActiveSuppliers, lblInactiveSuppliers });

            // Search Panel
            Panel pnlSearch = new Panel
            {
                Location = new Point(15, 105),
                Size = new Size(tpSuppliers.Width - 30, 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtSearchSupplier = new TextBox
            {
                Location = new Point(0, 5),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Search suppliers...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchSupplier.TextChanged += TxtSearchSupplier_TextChanged!;

            Button btnAddSupplier = new Button
            {
                Text = "+ Add New",
                Location = new Point(310, 5),
                Size = new Size(100, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnAddSupplier.Click += BtnAddSupplier_Click!;

            Button btnEditSupplier = new Button
            {
                Text = "Edit",
                Location = new Point(420, 5),
                Size = new Size(80, 35),
                BackColor = DeepSeekAccent,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnEditSupplier.Click += BtnEditSelectedSupplier_Click!;

            Button btnToggleSupplier = new Button
            {
                Text = "Toggle",
                Location = new Point(510, 5),
                Size = new Size(80, 35),
                BackColor = DeepSeekWarning,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnToggleSupplier.Click += BtnToggleSupplierStatus_Click!;

            pnlSearch.Controls.AddRange(new Control[] { txtSearchSupplier, btnAddSupplier, btnEditSupplier, btnToggleSupplier });

            // Suppliers Grid - FILL VERTICAL SPACE
            dgvSuppliers = CreateDataGridView(new Point(15, 160), new Size(tpSuppliers.Width - 30, 400));
            dgvSuppliers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // === ADD THESE LINES TO REMOVE BORDERS ===
            dgvSuppliers.BorderStyle = BorderStyle.None;
            dgvSuppliers.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvSuppliers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSuppliers.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSuppliers.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            // =========================================

            // ONLY add columns if they don't already exist
            if (dgvSuppliers.Columns.Count == 0)
            {
                dgvSuppliers.Columns.Add("Name", "Name");
                dgvSuppliers.Columns.Add("ContactNumber", "Contact #");
                dgvSuppliers.Columns.Add("Email", "Email");
                dgvSuppliers.Columns.Add("ItemCategory", "Category");
                dgvSuppliers.Columns.Add("Status", "Status");

                // Prevent user from resizing columns (keeps things stable)
                foreach (DataGridViewColumn col in dgvSuppliers.Columns)
                {
                    col.Resizable = DataGridViewTriState.False;
                }
            }
            // Apply initial column widths
            ApplySupplierColumnWidths();

            // Supplier Form Panel - Positioned at bottom
            pnlSupplierForm = new Panel
            {
                Location = new Point(15, 425),
                Size = new Size(tpSuppliers.Width - 30, 260),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormTitle = new Label
            {
                Text = "Supplier Details",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 10),
                AutoSize = true
            };

            // Row 1: Name and Contact
            Label lblName = new Label { Text = "Name*:", Location = new Point(15, 45), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            txtSupplierName = new TextBox { Location = new Point(80, 42), Size = new Size(200, 30), BackColor = DeepSeekBg, ForeColor = DeepSeekText, BorderStyle = BorderStyle.FixedSingle };

            Label lblContact = new Label { Text = "Contact #:", Location = new Point(300, 45), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            txtSupplierContact = new TextBox
            {
                Location = new Point(370, 42),
                Size = new Size(180, 30),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 11 // ▼ Added restriction to 11 characters
            };

            // ▼ Added restriction to only accept numbers
            txtSupplierContact.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; // Block all non-numbers
                }
            };

            // Row 2: Email and Category
            Label lblEmail = new Label { Text = "Email:", Location = new Point(15, 85), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            txtSupplierEmail = new TextBox { Location = new Point(80, 82), Size = new Size(200, 30), BackColor = DeepSeekBg, ForeColor = DeepSeekText, BorderStyle = BorderStyle.FixedSingle };

            Label lblCategory = new Label { Text = "Category:", Location = new Point(300, 85), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            cmbItemCategory = new ComboBox
            {
                Location = new Point(370, 82),
                Size = new Size(180, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };
            cmbItemCategory.Items.AddRange(new object[] { "Coffee Beans", "Dairy", "Syrups", "Sweeteners", "Flour", "Cheese", "Fruits", "Meat", "Packaging", "Equipment" });

            // Row 3: Address
            Label lblAddress = new Label { Text = "Address:", Location = new Point(15, 125), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = DeepSeekTextMuted };
            txtSupplierAddress = new TextBox { Location = new Point(80, 122), Size = new Size(300, 30), BackColor = DeepSeekBg, ForeColor = DeepSeekText, BorderStyle = BorderStyle.FixedSingle };

            // Row 4: Buttons
            btnSaveSupplier = new Button
            {
                Text = "Save Supplier",
                Location = new Point(15, 158),
                Size = new Size(120, 28),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnSaveSupplier.Click += BtnSaveSupplier_Click!;

            btnCancelSupplier = new Button
            {
                Text = "Cancel",
                Location = new Point(145, 158),
                Size = new Size(100, 28),
                BackColor = DeepSeekTextMuted,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 }
            };
            btnCancelSupplier.Click += (s, e) => { pnlSupplierForm.Visible = false; ClearSupplierForm(); };

            pnlSupplierForm.Controls.AddRange(new Control[] {
        lblFormTitle,
        lblName, txtSupplierName,
        lblContact, txtSupplierContact,
        lblEmail, txtSupplierEmail,
        lblCategory, cmbItemCategory,
        lblAddress, txtSupplierAddress,
        btnSaveSupplier, btnCancelSupplier
    });

            tpSuppliers.Controls.AddRange(new Control[] { pnlStats, pnlSearch, dgvSuppliers, pnlSupplierForm });

            // Handle tab page resize - updated for taller form
            tpSuppliers.Resize += (s, e) =>
            {
                int tabWidth = tpSuppliers.Width - 30;
                int tabHeight = tpSuppliers.Height;

                pnlStats.Width = tabWidth;
                pnlSearch.Width = tabWidth;
                dgvSuppliers.Width = tabWidth;

                // Calculate remaining vertical space
                // Grid starts at Y=160, form is at bottom with a fixed height of ~220
                // Leave 240px for the form + some padding
                int gridHeight = tabHeight - 160 - 240;
                if (gridHeight < 150) gridHeight = 150; // Minimum height

                dgvSuppliers.Height = gridHeight;

                pnlSupplierForm.Width = tabWidth;
                pnlSupplierForm.Location = new Point(15, 160 + gridHeight + 10);
                pnlSupplierForm.Height = 220;

                // Recalculate column widths
                ApplySupplierColumnWidths();
            };

            // ========== TAB 2: ASSIGN INGREDIENTS ==========
            TabPage tpAssignIngredients = new TabPage("Assign Ingredients")
            {
                BackColor = DeepSeekBg,
                AutoScroll = true,
                Padding = new Padding(10)  // Add padding
            };
            tpAssignIngredients.Name = "tpAssignIngredients";

            Panel pnlAssign = CreateAssignIngredientsPanel();
            tpAssignIngredients.Controls.Add(pnlAssign);

            // ========== TAB 3: CREATE PURCHASE ORDER ==========
            TabPage tpCreateOrder = new TabPage("Create Purchase Order");
            tpCreateOrder.BackColor = DeepSeekBg;
            tpCreateOrder.AutoScroll = true;

            Panel pnlCreateOrder = CreatePurchaseOrderPanel();
            tpCreateOrder.Controls.Add(pnlCreateOrder);

            // ========== TAB 4: PURCHASE ORDERS LIST ==========
            TabPage tpOrdersList = new TabPage("Purchase Orders List");
            tpOrdersList.BackColor = DeepSeekBg;

            Panel pnlOrdersList = CreatePurchaseOrdersListPanel();
            tpOrdersList.Controls.Add(pnlOrdersList);

            tcSupplier.TabPages.Add(tpSuppliers);
            tcSupplier.TabPages.Add(tpAssignIngredients);
            tcSupplier.TabPages.Add(tpCreateOrder);
            tcSupplier.TabPages.Add(tpOrdersList);

            // Apply custom styling
            StyleTabControl(tcSupplier);

            pnlContent.Controls.AddRange(new Control[] { lblTitle, tcSupplier });

            try { LoadSuppliers(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            try { LoadPurchaseOrders(); } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }

            pnlContent.Resize += (s, e) =>
            {
                if (tcSupplier != null)
                {
                    tcSupplier.Size = new Size(pnlContent.Width - 60, pnlContent.Height - 100);
                }
            };
        }

        private void ApplySupplierColumnWidths()
        {
            if (dgvSuppliers == null || dgvSuppliers.Columns.Count < 5) return;
            if (dgvSuppliers.Width <= 0) return;

            // Account for the vertical scrollbar if visible
            int availableWidth = dgvSuppliers.ClientSize.Width - 2;

            // Proportions (must total 100)
            int nameWidth = (int)(availableWidth * 0.30);
            int contactWidth = (int)(availableWidth * 0.15);
            int emailWidth = (int)(availableWidth * 0.25);
            int categoryWidth = (int)(availableWidth * 0.15);
            int statusWidth = availableWidth - nameWidth - contactWidth - emailWidth - categoryWidth;

            dgvSuppliers.Columns["Name"].Width = nameWidth;
            dgvSuppliers.Columns["ContactNumber"].Width = contactWidth;
            dgvSuppliers.Columns["Email"].Width = emailWidth;
            dgvSuppliers.Columns["ItemCategory"].Width = categoryWidth;
            dgvSuppliers.Columns["Status"].Width = statusWidth;
        }
        private void RefreshCreatePurchaseOrderIngredients()
        {
            // This method refreshes the ingredients list in the Create Purchase Order tab
            if (cmbSupplierSelect != null && cmbSupplierSelect.SelectedItem != null)
            {
                var currentSupplier = cmbSupplierSelect.SelectedItem as Supplier;
                if (currentSupplier != null)
                {
                    // Reload the ingredients for the current supplier
                    LoadIngredientsForOrder();
                }
            }
        }

        private void RefreshSupplierComboInCreateOrder()
        {
            // Refresh the supplier combo box in the Create Purchase Order tab
            if (cmbSupplierSelect != null)
            {
                var currentSupplier = cmbSupplierSelect.SelectedItem as Supplier;
                int? currentSupplierId = currentSupplier?.Id;

                cmbSupplierSelect.Items.Clear();
                var suppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList();

                foreach (var supplier in suppliers)
                {
                    cmbSupplierSelect.Items.Add(supplier);
                }
                cmbSupplierSelect.DisplayMember = "Name";
                cmbSupplierSelect.ValueMember = "Id";

                if (currentSupplierId.HasValue && suppliers.Any(s => s.Id == currentSupplierId.Value))
                {
                    cmbSupplierSelect.SelectedItem = suppliers.First(s => s.Id == currentSupplierId.Value);
                }
                else if (cmbSupplierSelect.Items.Count > 0)
                {
                    cmbSupplierSelect.SelectedIndex = 0;
                }
            }
        }
        private Panel CreateAssignIngredientsPanel()
        {
            Panel pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = DeepSeekBg,
                AutoScroll = false, // We'll let internal controls handle scroll
                Padding = new Padding(15)
            };

            // Track edit mode state
            bool isEditMode = false;

            // ▼▼▼ THE FIX: Track checked IDs independently of the UI filter ▼▼▼
            HashSet<int> selectedIngredientIds = new HashSet<int>();
            // ▲▲▲ END OF FIX ▲▲▲

            // Supplier Selection Panel (Docked Top)
            Panel pnlSupplierSelect = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None
            };
            pnlSupplierSelect.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlSupplierSelect.Width - 1, pnlSupplierSelect.Height - 1);
                }
            };

            Label lblSelectSupplier = new Label
            {
                Text = "Select Supplier:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(15, 25),
                AutoSize = true
            };

            ComboBox cmbSupplierForIngredients = new ComboBox
            {
                Location = new Point(150, 22),
                Size = new Size(350, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Name = "cmbSupplierForIngredients",
                DropDownWidth = 350,
                IntegralHeight = false,
                MaxDropDownItems = 10
            };

            // Load all suppliers into the combo box
            var allSuppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList();
            foreach (var supplier in allSuppliers)
            {
                cmbSupplierForIngredients.Items.Add(supplier);
            }
            cmbSupplierForIngredients.DisplayMember = "Name";
            cmbSupplierForIngredients.ValueMember = "Id";

            if (cmbSupplierForIngredients.Items.Count > 0)
            {
                cmbSupplierForIngredients.SelectedIndex = 0;
            }

            pnlSupplierSelect.Controls.AddRange(new Control[] { lblSelectSupplier, cmbSupplierForIngredients });

            // Ingredients List Panel (Docked Fill)
            Panel pnlIngredients = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.None
            };
            pnlIngredients.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(DeepSeekBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlIngredients.Width - 1, pnlIngredients.Height - 1);
                }
            };

            // Action Buttons Panel (Docked Top inside ingredients panel)
            Panel pnlActions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                Padding = new Padding(15)
            };

            // Search bar
            Label lblSearchIngredients = new Label
            {
                Text = "Search:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = DeepSeekTextMuted,
                Location = new Point(15, 15),
                AutoSize = true
            };

            TextBox txtIngredientSearch = new TextBox
            {
                Location = new Point(110, 12),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Type to filter ingredients...",
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnEditAssignments = new Button
            {
                Text = "✏️ Edit Assignments",
                Location = new Point(15, 55),
                Size = new Size(180, 35),
                BackColor = DeepSeekInfo,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };

            Button btnSaveAssignments = new Button
            {
                Text = "💾 Save Assignments",
                Location = new Point(205, 55),
                Size = new Size(180, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Visible = false
            };

            pnlActions.Controls.AddRange(new Control[] { lblSearchIngredients, txtIngredientSearch, btnEditAssignments, btnSaveAssignments });

            // CheckedListBox (Docked Fill)
            CheckedListBox clbIngredients = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11),
                CheckOnClick = true,
                Enabled = false  // LOCKED BY DEFAULT
            };

            clbIngredients.ItemCheck += (s, e) =>
            {
                // Only track check changes when the user is in edit mode
                if (!isEditMode) return;

                // ItemCheck fires BEFORE the state changes, so we invert the current state
                var item = clbIngredients.Items[e.Index] as Ingredient;
                if (item == null) return;

                bool isNowChecked = e.NewValue == CheckState.Checked;

                // Delay the set update so it happens after the UI updates
                clbIngredients.BeginInvoke(new Action(() =>
                {
                    if (isNowChecked)
                        selectedIngredientIds.Add(item.Id);
                    else
                        selectedIngredientIds.Remove(item.Id);
                }));
            };

            // Load all ingredients initially
            List<Ingredient> allIngredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();

            // Function to refresh the checked list box based on search text
            void RefreshIngredientList(string searchText)
            {
                clbIngredients.BeginUpdate();
                clbIngredients.Items.Clear();

                var filteredIngredients = allIngredients
                    .Where(i => string.IsNullOrEmpty(searchText) || i.Name.ToLower().Contains(searchText.ToLower()))
                    .ToList();

                foreach (var ingredient in filteredIngredients)
                {
                    // Check if this ingredient is in our tracking list
                    bool isChecked = selectedIngredientIds.Contains(ingredient.Id);
                    clbIngredients.Items.Add(ingredient, isChecked);
                }
                clbIngredients.DisplayMember = "Name";
                clbIngredients.ValueMember = "Id";
                clbIngredients.EndUpdate();
            }

            // Initial load
            RefreshIngredientList("");

            // Search text changed event
            txtIngredientSearch.TextChanged += (s, e) =>
            {
                RefreshIngredientList(txtIngredientSearch.Text);
            };

            // Local helper: refresh the checked state for a given supplier
            void LoadChecksForSupplier(Supplier supplier)
            {
                selectedIngredientIds.Clear();

                var assignedIds = dbService.GetSupplierIngredients(supplier.Id);
                supplierIngredientsCache[supplier.Id] = assignedIds;

                foreach (var id in assignedIds)
                {
                    selectedIngredientIds.Add(id);
                }

                RefreshIngredientList(txtIngredientSearch.Text);
            }

            // Load assigned ingredients when supplier changes
            cmbSupplierForIngredients.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSupplierForIngredients.SelectedItem is Supplier supplier)
                {
                    LoadChecksForSupplier(supplier);

                    // Reset edit mode when supplier changes
                    if (isEditMode)
                    {
                        isEditMode = false;
                        clbIngredients.Enabled = false;
                        btnEditAssignments.Text = "✏️ Edit Assignments";
                        btnEditAssignments.BackColor = DeepSeekInfo;
                        btnSaveAssignments.Visible = false;
                    }
                }
            };

            // Edit Assignments button click
            btnEditAssignments.Click += (s, e) =>
            {
                if (!isEditMode)
                {
                    isEditMode = true;
                    clbIngredients.Enabled = true;
                    btnEditAssignments.Text = "✖️ Cancel Edit";
                    btnEditAssignments.BackColor = DeepSeekWarning;
                    btnSaveAssignments.Visible = true;
                }
                else
                {
                    isEditMode = false;
                    clbIngredients.Enabled = false;
                    btnEditAssignments.Text = "✏️ Edit Assignments";
                    btnEditAssignments.BackColor = DeepSeekInfo;
                    btnSaveAssignments.Visible = false;

                    // Reload original assignments (discards unsaved changes)
                    if (cmbSupplierForIngredients.SelectedItem is Supplier supplier)
                    {
                        LoadChecksForSupplier(supplier);
                    }
                }
            };

            // Save Assignments button click
            btnSaveAssignments.Click += (s, e) =>
            {
                if (cmbSupplierForIngredients.SelectedItem is Supplier supplier)
                {
                    // Save ALL currently tracked IDs, not just the ones visible in the filter
                    var selectedIngredients = selectedIngredientIds.ToList();

                    dbService.SaveSupplierIngredients(supplier.Id, selectedIngredients);
                    supplierIngredientsCache[supplier.Id] = selectedIngredients;

                    RefreshCreatePurchaseOrderIngredients();
                    RefreshSupplierComboInCreateOrder();

                    MessageBox.Show($"Ingredients assigned to {supplier.Name} saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    isEditMode = false;
                    clbIngredients.Enabled = false;
                    btnEditAssignments.Text = "✏️ Edit Assignments";
                    btnEditAssignments.BackColor = DeepSeekInfo;
                    btnSaveAssignments.Visible = false;
                }
            };

            // Add controls in correct docking order
            pnlIngredients.Controls.Add(clbIngredients); // Fill (added first so it fills remaining space)
            pnlIngredients.Controls.Add(pnlActions);    // Top (added second so it stays on top)

            pnlMain.Controls.Add(pnlIngredients);       // Fill (added first)
            pnlMain.Controls.Add(pnlSupplierSelect);    // Top (added second)

            // Prime the initial selection
            if (cmbSupplierForIngredients.SelectedItem is Supplier initialSupplier)
            {
                LoadChecksForSupplier(initialSupplier);
            }

            return pnlMain;
        }

        private Panel CreatePurchaseOrderPanel()
        {
            Panel pnlMain = new Panel
            {
                Location = new Point(15, 15),
                Size = new Size(1350, 750),
                BackColor = DeepSeekBg,
                AutoScroll = true
            };

            // ===== SUPPLIER SELECTION SECTION =====
            Panel pnlSupplierInfo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1300, 90),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSelectSupplier = new Label
            {
                Text = "Supplier:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(20, 20),
                AutoSize = true
            };

            cmbSupplierSelect = new ComboBox
            {
                Location = new Point(110, 18),
                Size = new Size(280, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekBg,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };

            try
            {
                var suppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList();
                foreach (var supplier in suppliers) cmbSupplierSelect.Items.Add(supplier);
                cmbSupplierSelect.DisplayMember = "Name";
                cmbSupplierSelect.ValueMember = "Id";
            }
            catch { }

            Label lblSupplierContact = new Label { Text = "Contact:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DeepSeekTextMuted, Location = new Point(420, 22), AutoSize = true };
            Label lblContactValue = new Label { Text = "-", Font = new Font("Segoe UI", 10), ForeColor = DeepSeekAccent, Location = new Point(490, 22), AutoSize = true, Name = "lblContactValue" };

            Label lblCategoryLabel = new Label { Text = "Category:", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = DeepSeekTextMuted, Location = new Point(420, 50), AutoSize = true };
            Label lblCategoryValue = new Label { Text = "-", Font = new Font("Segoe UI", 10), ForeColor = DeepSeekAccent, Location = new Point(490, 50), AutoSize = true, Name = "lblCategoryValue" };

            cmbSupplierSelect.SelectedIndexChanged += (s, e) =>
            {
                if (cmbSupplierSelect.SelectedItem is Supplier supplier)
                {
                    lblContactValue.Text = supplier.ContactNumber ?? "-";
                    lblCategoryValue.Text = supplier.ItemCategory ?? "-";
                    LoadIngredientsForOrder();
                }
            };

            pnlSupplierInfo.Controls.AddRange(new Control[] { lblSelectSupplier, cmbSupplierSelect, lblSupplierContact, lblContactValue, lblCategoryLabel, lblCategoryValue });

            // ===== LEFT PANEL: AVAILABLE INGREDIENTS =====
            Panel pnlLeft = new Panel
            {
                Location = new Point(0, 100),
                Size = new Size(760, 600),
                BackColor = DeepSeekBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblIngredients = new Label { Text = "Available Ingredients", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(15, 15), AutoSize = true };

            dgvIngredientsForOrder = CreateDataGridView(new Point(15, 50), new Size(730, 450));
            dgvIngredientsForOrder.Columns.Clear();
            dgvIngredientsForOrder.Columns.Add("Id", "ID");
            dgvIngredientsForOrder.Columns.Add("Name", "Ingredient Name");
            dgvIngredientsForOrder.Columns.Add("Unit", "Unit");
            dgvIngredientsForOrder.Columns.Add("CurrentStock", "Current Stock");

            dgvIngredientsForOrder.Columns["Id"].Visible = false;
            dgvIngredientsForOrder.Columns["Name"].FillWeight = 50;
            dgvIngredientsForOrder.Columns["Unit"].FillWeight = 15;
            dgvIngredientsForOrder.Columns["CurrentStock"].FillWeight = 35;

            // ADD TO ORDER ACTION PANEL
            Panel pnlAddAction = new Panel
            {
                Location = new Point(15, 520),
                Size = new Size(730, 60),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblQtyPrompt = new Label { Text = "Quantity:", Location = new Point(15, 18), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            NumericUpDown nudOrderQty = new NumericUpDown { Location = new Point(100, 15), Size = new Size(100, 30), Minimum = 1, Maximum = 10000, Value = 1, BackColor = DeepSeekBg, ForeColor = DeepSeekText, Font = new Font("Segoe UI", 11) };

            btnAddToOrder = new Button
            {
                Text = "+ Add to Order",
                Location = new Point(230, 12),
                Size = new Size(150, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 }
            };

            btnAddToOrder.Click += (s, e) =>
            {
                if (dgvIngredientsForOrder?.CurrentRow == null)
                {
                    MessageBox.Show("Please select an ingredient first.");
                    return;
                }

                int ingId = Convert.ToInt32(dgvIngredientsForOrder.CurrentRow.Cells["Id"].Value);
                var ing = dbService.GetIngredientById(ingId);
                if (ing == null) return;

                ShowAddToOrderDialog(ing);
            };

            pnlAddAction.Controls.AddRange(new Control[] { lblQtyPrompt, nudOrderQty, btnAddToOrder });
            pnlLeft.Controls.AddRange(new Control[] { lblIngredients, dgvIngredientsForOrder, pnlAddAction });

            // ===== RIGHT PANEL: ORDER CART =====
            Panel pnlRight = new Panel
            {
                Location = new Point(770, 100),
                Size = new Size(530, 600),
                BackColor = DeepSeekBg,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblCart = new Label { Text = "Order Items", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekText, Location = new Point(15, 15), AutoSize = true };

            dgvOrderCart = CreateDataGridView(new Point(15, 50), new Size(500, 450));
            dgvOrderCart.Columns.Clear();
            dgvOrderCart.Columns.Add("IngredientId", "ID");
            dgvOrderCart.Columns.Add("Supplier", "Supplier");
            dgvOrderCart.Columns.Add("Name", "Ingredient");
            dgvOrderCart.Columns.Add("Qty", "Qty");
            dgvOrderCart.Columns.Add("Unit", "Unit");

            dgvOrderCart.Columns["IngredientId"].Visible = false;
            dgvOrderCart.Columns["Supplier"].FillWeight = 30;
            dgvOrderCart.Columns["Name"].FillWeight = 40;
            dgvOrderCart.Columns["Qty"].FillWeight = 15;
            dgvOrderCart.Columns["Unit"].FillWeight = 15;

            // CART ACTION PANEL
            Panel pnlCartAction = new Panel
            {
                Location = new Point(15, 520),
                Size = new Size(500, 60),
                BackColor = DeepSeekSurface,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnRemoveFromCart = new Button { Text = "Remove", Location = new Point(15, 15), Size = new Size(100, 30), BackColor = DeepSeekDanger, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 } };
            btnRemoveFromCart.Click += BtnRemoveFromCart_Click!;

            Label lblTotalLabel = new Label { Text = "Total Suppliers:", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = DeepSeekTextMuted, Location = new Point(130, 20), AutoSize = true };
            Label lblTotalCost = new Label { Text = "0", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = DeepSeekSuccess, Location = new Point(250, 16), AutoSize = true, Name = "lblTotalCost" };

            btnSubmitOrder = new Button { Text = "Create POs", Location = new Point(360, 12), Size = new Size(125, 35), BackColor = DeepSeekSuccess, ForeColor = DeepSeekText, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatAppearance = { BorderSize = 0 } };
            btnSubmitOrder.Click += BtnSubmitOrder_Click!;

            pnlCartAction.Controls.AddRange(new Control[] { btnRemoveFromCart, lblTotalLabel, lblTotalCost, btnSubmitOrder });

            pnlRight.Controls.AddRange(new Control[] { lblCart, dgvOrderCart, pnlCartAction });

            pnlMain.Controls.Add(pnlSupplierInfo);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Controls.Add(pnlRight);

            if (cmbSupplierSelect.Items.Count > 0) cmbSupplierSelect.SelectedIndex = 0;

            return pnlMain;
        }

        private void ShowAddToOrderDialog(Ingredient ingredient)
        {
            // Load packaging variants
            List<PackagingVariant> variants = new List<PackagingVariant>();
            using (var context = new POSDbContext())
            {
                variants = context.PackagingVariants.Where(v => v.IngredientId == ingredient.Id).ToList();
            }

            // If no variants exist, add a default "Bulk" option
            if (variants.Count == 0)
            {
                variants.Add(new PackagingVariant { Id = 0, VariantName = "Bulk", Quantity = 1, Unit = ingredient.Unit ?? "g", Cost = 0 });
            }

            var inventory = dbService.GetInventoryForIngredient(ingredient.Id);
            decimal currentStock = inventory?.Quantity ?? 0;
            int minStock = ingredient.MinimumStock;
            decimal suggestedBaseQty = currentStock < minStock ? minStock - currentStock : 0;

            using (Form qtyDialog = new Form())
            {
                qtyDialog.Text = $"Add to Order: {ingredient.Name}";
                qtyDialog.Size = new Size(480, 330);
                qtyDialog.StartPosition = FormStartPosition.CenterParent;
                qtyDialog.BackColor = DeepSeekSurface;
                qtyDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                qtyDialog.MaximizeBox = false;
                qtyDialog.MinimizeBox = false;

                // Labels
                Label lblCurrent = new Label { Text = $"Current Stock: {currentStock:F1} {ingredient.Unit}", Location = new Point(20, 20), AutoSize = true, ForeColor = DeepSeekText };
                Label lblPack = new Label { Text = "Packaging:", Location = new Point(20, 60), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                Label lblQty = new Label { Text = "Quantity:", Location = new Point(20, 100), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                Label lblTotalInfo = new Label { Text = "Total: 0", Location = new Point(20, 140), AutoSize = true, ForeColor = DeepSeekAccent, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

                // Variant Dropdown
                ComboBox cmbPack = new ComboBox
                {
                    Location = new Point(120, 57),
                    Size = new Size(320, 30),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText,
                    Font = new Font("Segoe UI", 11)
                };

                foreach (var v in variants)
                {
                    cmbPack.Items.Add($"{v.VariantName} ({v.Quantity} {v.Unit})");
                }
                cmbPack.SelectedIndex = 0;

                // Qty Input
                NumericUpDown nudQty = new NumericUpDown
                {
                    Location = new Point(120, 97),
                    Size = new Size(100, 30),
                    Minimum = 1,
                    Maximum = 10000,
                    Value = 1,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText,
                    Font = new Font("Segoe UI", 11)
                };

                // Action to calculate total
                Action updateTotal = () =>
                {
                    if (cmbPack.SelectedIndex < 0) return;
                    var selectedVariant = variants[cmbPack.SelectedIndex];
                    decimal baseQtyPerPack = UnitConverter.ConvertToBase(selectedVariant.Quantity, selectedVariant.Unit, ingredient.Unit ?? "g");
                    decimal totalBase = baseQtyPerPack * nudQty.Value;
                    lblTotalInfo.Text = $"Total Base Quantity: {totalBase:F1} {ingredient.Unit}";
                };

                cmbPack.SelectedIndexChanged += (s, e) => updateTotal();
                nudQty.ValueChanged += (s, e) => updateTotal();
                updateTotal(); // Initial calc

                // Buttons
                Button btnAdd = new Button
                {
                    Text = "Add to Order",
                    Location = new Point(120, 200),
                    Size = new Size(150, 40),
                    BackColor = DeepSeekSuccess,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(280, 200),
                    Size = new Size(100, 40),
                    BackColor = DeepSeekDanger,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };

                qtyDialog.Controls.AddRange(new Control[] { lblCurrent, lblPack, cmbPack, lblQty, nudQty, lblTotalInfo, btnAdd, btnCancel });

                if (qtyDialog.ShowDialog() == DialogResult.OK)
                {
                    var selectedSupplier = cmbSupplierSelect.SelectedItem as Supplier;
                    if (selectedSupplier == null) return;

                    var selectedVariant = variants[cmbPack.SelectedIndex];
                    decimal baseQtyPerPack = UnitConverter.ConvertToBase(selectedVariant.Quantity, selectedVariant.Unit, ingredient.Unit ?? "g");
                    decimal totalBaseQty = baseQtyPerPack * nudQty.Value;

                    var existingItem = orderCart.FirstOrDefault(item =>
                        item.SupplierId == selectedSupplier.Id &&
                        item.IngredientId == ingredient.Id &&
                        item.PackagingVariantId == (selectedVariant.Id == 0 ? null : selectedVariant.Id));

                    if (existingItem != null)
                    {
                        existingItem.Quantity += nudQty.Value;
                        existingItem.BaseQuantity += totalBaseQty;
                    }
                    else
                    {
                        orderCart.Add(new PurchaseOrderCartItem
                        {
                            SupplierId = selectedSupplier.Id,
                            SupplierName = selectedSupplier.Name,
                            IngredientId = ingredient.Id,
                            IngredientName = ingredient.Name,
                            PackagingVariantId = selectedVariant.Id == 0 ? null : selectedVariant.Id,
                            VariantName = selectedVariant.VariantName,
                            Quantity = nudQty.Value,
                            BaseQuantity = totalBaseQty,
                            Unit = ingredient.Unit ?? "g",
                            UnitPrice = selectedVariant.Cost
                        });
                    }

                    RefreshOrderCart();
                }
            }
        }

        private void AddIngredientToCart(Ingredient ing, decimal qty)
        {
            // Check if we need to use a packaging variant (for now, we default to base unit)
            decimal cost = 0;
            string variantName = "Bulk";

            // If the ingredient has a packaging variant, use its cost
            using (var context = new POSDbContext())
            {
                var variant = context.PackagingVariants.FirstOrDefault(v => v.IngredientId == ing.Id);
                if (variant != null)
                {
                    cost = variant.Cost;
                    variantName = variant.VariantName;
                }
            }

            var existing = orderCart.FirstOrDefault(c => c.IngredientId == ing.Id && c.VariantName == variantName);
            if (existing != null)
            {
                existing.Quantity += qty;
                existing.BaseQuantity += qty;
            }
            else
            {
                orderCart.Add(new PurchaseOrderCartItem
                {
                    IngredientId = ing.Id,
                    IngredientName = ing.Name,
                    VariantName = variantName,
                    Quantity = qty,
                    BaseQuantity = qty,
                    Unit = ing.Unit ?? "g",
                    UnitPrice = cost
                });
            }

            RefreshOrderCart();
        }

        private Panel CreatePurchaseOrdersListPanel()
        {
            Panel pnlMain = new Panel
            {
                Location = new Point(15, 15),
                Size = new Size(1350, 700),
                BackColor = DeepSeekBg
            };

            Label lblOrdersTitle = new Label
            {
                Text = "Purchase Orders",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = DeepSeekText,
                Location = new Point(0, 0),
                AutoSize = true
            };

            // Search and Filter Panel
            Panel pnlFilter = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(1350, 50)
            };

            TextBox txtSearchPO = new TextBox
            {
                Location = new Point(0, 8),
                Size = new Size(300, 35),
                Font = new Font("Segoe UI", 11),
                PlaceholderText = "Search by PO # or Supplier...",
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearchPO.TextChanged += (s, e) => FilterPurchaseOrders(txtSearchPO.Text);

            ComboBox cmbStatusFilter = new ComboBox
            {
                Location = new Point(320, 8),
                Size = new Size(150, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                BackColor = DeepSeekSurface,
                ForeColor = DeepSeekText
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Received", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => FilterPurchaseOrdersByStatus(cmbStatusFilter.SelectedItem?.ToString() ?? "All", txtSearchPO.Text);

            pnlFilter.Controls.AddRange(new Control[] { txtSearchPO, cmbStatusFilter });

            // Purchase Orders Grid
            dgvPurchaseOrders = CreateDataGridView(new Point(0, 100), new Size(1350, 550));
            dgvPurchaseOrders.Columns.Add("Id", "PO #");
            dgvPurchaseOrders.Columns.Add("Supplier", "Supplier");
            dgvPurchaseOrders.Columns.Add("Date", "Date");
            dgvPurchaseOrders.Columns.Add("Items", "Items");
            dgvPurchaseOrders.Columns.Add("Total", "Total");
            dgvPurchaseOrders.Columns.Add("Status", "Status");

            dgvPurchaseOrders.Columns["Id"].Width = 120;
            dgvPurchaseOrders.Columns["Supplier"].Width = 200;
            dgvPurchaseOrders.Columns["Date"].Width = 120;
            dgvPurchaseOrders.Columns["Items"].Width = 100;
            dgvPurchaseOrders.Columns["Total"].Width = 120;
            dgvPurchaseOrders.Columns["Status"].Width = 100;

            // In the Purchase Orders Grid, add another button column
            DataGridViewButtonColumn btnPartialReceive = new DataGridViewButtonColumn
            {
                Name = "PartialReceiveBtn",
                HeaderText = "",
                Text = "Receive",
                UseColumnTextForButtonValue = true,
                Width = 70
            };
            dgvPurchaseOrders.Columns.Add(btnPartialReceive);

            DataGridViewButtonColumn btnView = new DataGridViewButtonColumn
            {
                Name = "ViewBtn",
                HeaderText = "",
                Text = "View",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvPurchaseOrders.Columns.Add(btnView);

            dgvPurchaseOrders.CellClick += DgvPurchaseOrders_CellClick!;

            pnlMain.Controls.AddRange(new Control[] { lblOrdersTitle, pnlFilter, dgvPurchaseOrders });


            return pnlMain;
        }

        private void LoadSupplierIngredientsCache()
        {
            supplierIngredientsCache.Clear();
            try
            {
                var allAssignments = dbService.GetAllSupplierIngredients();
                foreach (var assignment in allAssignments)
                {
                    supplierIngredientsCache[assignment.Key] = assignment.Value;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading supplier ingredients cache: {ex.Message}");
                var suppliers = dbService.GetAllSuppliers();
                foreach (var supplier in suppliers)
                {
                    supplierIngredientsCache[supplier.Id] = new List<int>();
                }
            }
        }

        private void LoadSupplierCombo()
        {
            if (cmbSupplierSelect == null) return;

            // Store current selection if any
            var currentSupplier = cmbSupplierSelect.SelectedItem as Supplier;
            int? currentSupplierId = currentSupplier?.Id;

            cmbSupplierSelect.Items.Clear();
            try
            {
                var suppliers = dbService.GetAllSuppliers().Where(s => s.IsActive).ToList(); // use ToList
                foreach (var supplier in suppliers)
                {
                    cmbSupplierSelect.Items.Add(supplier);
                }
                cmbSupplierSelect.DisplayMember = "Name";
                cmbSupplierSelect.ValueMember = "Id";

                if (currentSupplierId.HasValue && suppliers.Any(s => s.Id == currentSupplierId.Value))
                {
                    cmbSupplierSelect.SelectedItem = suppliers.First(s => s.Id == currentSupplierId.Value);
                }
                else if (cmbSupplierSelect.Items.Count > 0)
                {
                    cmbSupplierSelect.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading suppliers: {ex.Message}");
            }
        }

        private void LoadIngredientsForOrder()
        {
            if (dgvIngredientsForOrder == null) return;
            dgvIngredientsForOrder.Rows.Clear();

            try
            {
                var supplier = cmbSupplierSelect?.SelectedItem as Supplier;
                if (supplier == null)
                {
                    dgvIngredientsForOrder.Rows.Add("", "Please select a supplier first", "", "", "", "");
                    return;
                }

                List<int> supplierIngredientIds;
                if (supplierIngredientsCache.ContainsKey(supplier.Id))
                {
                    supplierIngredientIds = supplierIngredientsCache[supplier.Id];
                }
                else
                {
                    supplierIngredientIds = dbService.GetSupplierIngredients(supplier.Id);
                    supplierIngredientsCache[supplier.Id] = supplierIngredientIds;
                }

                var allIngredients = dbService.GetAllIngredients().Where(i => i.IsActive).ToList();
                var inventory = dbService.GetAllInventory();

                var filteredIngredients = allIngredients.Where(i => supplierIngredientIds.Contains(i.Id)).ToList();

                // Clear and add columns
                dgvIngredientsForOrder.Columns.Clear();
                dgvIngredientsForOrder.Columns.Add("Id", "ID");
                dgvIngredientsForOrder.Columns.Add("Name", "Ingredient Name");
                dgvIngredientsForOrder.Columns.Add("Unit", "Unit");
                dgvIngredientsForOrder.Columns.Add("CurrentStock", "Current Stock");
                dgvIngredientsForOrder.Columns.Add("MinStock", "Min Stock");
                dgvIngredientsForOrder.Columns.Add("Status", "Status");
                dgvIngredientsForOrder.Columns.Add("SuggestedQty", "Suggested Qty");

                dgvIngredientsForOrder.Columns["Id"].Width = 40;
                dgvIngredientsForOrder.Columns["Name"].Width = 180;
                dgvIngredientsForOrder.Columns["Unit"].Width = 50;
                dgvIngredientsForOrder.Columns["CurrentStock"].Width = 100;
                dgvIngredientsForOrder.Columns["MinStock"].Width = 80;
                dgvIngredientsForOrder.Columns["Status"].Width = 80;
                dgvIngredientsForOrder.Columns["SuggestedQty"].Width = 100;

                foreach (var ingredient in filteredIngredients)
                {
                    var stock = inventory.FirstOrDefault(i => i.IngredientId == ingredient.Id);
                    decimal currentStock = stock?.Quantity ?? 0;

                    // Low Stock = 50% of Minimum Stock
                    decimal lowStockThreshold = ingredient.MinimumStock * 0.5m;

                    // Suggested quantity = Minimum Stock - Current Stock (only if current stock < minimum)
                    decimal suggestedQty = currentStock < ingredient.MinimumStock ? ingredient.MinimumStock - currentStock : 0;

                    // Status: Low Stock if current stock <= 50% of minimum, otherwise In Stock
                    string status = currentStock <= lowStockThreshold ? "Low Stock" : "In Stock";

                    int rowIndex = dgvIngredientsForOrder.Rows.Add(
                        ingredient.Id,
                        ingredient.Name,
                        ingredient.Unit ?? "kg",
                        $"{currentStock:F1} {ingredient.Unit ?? "kg"}",
                        ingredient.MinimumStock,
                        status,
                        suggestedQty > 0 ? $"{suggestedQty:F0}" : "0"
                    );

                    // Color code the status
                    if (status == "Low Stock")
                    {
                        dgvIngredientsForOrder.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekDanger;
                        dgvIngredientsForOrder.Rows[rowIndex].Cells["Status"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else
                    {
                        dgvIngredientsForOrder.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekSuccess;
                    }
                }

                if (filteredIngredients.Count == 0)
                {
                    dgvIngredientsForOrder.Rows.Add("", "No ingredients assigned to this supplier", "", "", "", "");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ingredients: {ex.Message}");
                dgvIngredientsForOrder.Rows.Add("", $"Error: {ex.Message}", "", "", "", "");
            }
        }

        // Add this helper method to AdminDashboard.cs
        private decimal ConvertToDisplayQuantity(decimal quantity, string fromUnit, string toUnit)
        {
            if (fromUnit.ToLower() == toUnit.ToLower())
                return quantity;

            switch (fromUnit.ToLower())
            {
                case "kg":
                    if (toUnit.ToLower() == "g")
                        return quantity * 1000m;
                    return quantity;
                case "g":
                    if (toUnit.ToLower() == "kg")
                        return quantity / 1000m;
                    return quantity;
                case "l":
                    if (toUnit.ToLower() == "ml")
                        return quantity * 1000m;
                    return quantity;
                case "ml":
                    if (toUnit.ToLower() == "l")
                        return quantity / 1000m;
                    return quantity;
                default:
                    return quantity;
            }
        }

        private void BtnAddToOrder_Click(object sender, EventArgs e)
        {
            if (dgvIngredientsForOrder?.CurrentRow == null)
            {
                MessageBox.Show("Please select an ingredient first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ingredientId = Convert.ToInt32(dgvIngredientsForOrder.CurrentRow.Cells["Id"].Value);
            string ingredientName = dgvIngredientsForOrder.CurrentRow.Cells["Name"].Value?.ToString() ?? "";
            string baseUnit = dgvIngredientsForOrder.CurrentRow.Cells["Unit"].Value?.ToString() ?? "g";

            var ingredient = dbService.GetIngredientById(ingredientId);
            if (ingredient == null) return;

            // Load packaging variants
            List<PackagingVariant> variants = new List<PackagingVariant>();
            using (var context = new POSDbContext())
            {
                variants = context.PackagingVariants.Where(v => v.IngredientId == ingredientId).ToList();
            }

            // If no variants exist, add a dummy "Bulk" variant
            if (variants.Count == 0)
            {
                variants.Add(new PackagingVariant { Id = 0, VariantName = "Bulk", Quantity = 1, Unit = baseUnit });
            }

            // Get current stock
            var inventory = dbService.GetInventoryForIngredient(ingredientId);
            decimal currentStock = inventory?.Quantity ?? 0;
            int minStock = ingredient.MinimumStock;

            // Suggested quantity (in base units) = Minimum Stock - Current Stock
            decimal suggestedBaseQty = currentStock < minStock ? minStock - currentStock : 0;

            using (Form qtyDialog = new Form())
            {
                qtyDialog.Text = $"Order Quantity for {ingredientName}";
                qtyDialog.Size = new Size(520, 320);
                qtyDialog.StartPosition = FormStartPosition.CenterParent;
                qtyDialog.BackColor = DeepSeekSurface;
                qtyDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                qtyDialog.MaximizeBox = false;
                qtyDialog.MinimizeBox = false;

                // Suggested quantity label
                Label lblSuggested = new Label
                {
                    Text = suggestedBaseQty > 0 ? $"Suggested stock to add: {suggestedBaseQty:F0} {baseUnit}" : $"Current stock is above minimum.",
                    Location = new Point(20, 20),
                    Size = new Size(460, 35),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = suggestedBaseQty > 0 ? DeepSeekAccent : DeepSeekSuccess,
                };

                Label lblStockInfo = new Label
                {
                    Text = $"Current: {currentStock:F1} {baseUnit}   |   Minimum: {minStock} {baseUnit}",
                    Font = new Font("Segoe UI", 10),
                    ForeColor = DeepSeekTextMuted,
                    Location = new Point(20, 55),
                    AutoSize = true
                };

                // Packaging Selection
                Label lblPack = new Label { Text = "Packaging:", Location = new Point(20, 95), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                ComboBox cmbPack = new ComboBox
                {
                    Location = new Point(120, 92),
                    Size = new Size(200, 30),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText,
                    Font = new Font("Segoe UI", 11)
                };

                foreach (var v in variants)
                {
                    cmbPack.Items.Add($"{v.VariantName} ({v.Quantity} {v.Unit})");
                }
                cmbPack.SelectedIndex = 0;

                // Quantity Input
                Label lblQty = new Label { Text = "Quantity:", Location = new Point(20, 140), AutoSize = true, ForeColor = DeepSeekTextMuted, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                NumericUpDown nudQty = new NumericUpDown
                {
                    Location = new Point(120, 137),
                    Size = new Size(100, 30),
                    Minimum = 1,
                    Maximum = 10000,
                    Value = 1,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText,
                    Font = new Font("Segoe UI", 11)
                };

                Label lblTotalInfo = new Label
                {
                    Text = "Total Base Quantity: 0 g",
                    Location = new Point(240, 140),
                    AutoSize = true,
                    ForeColor = DeepSeekAccent,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };

                // Calculate and suggest packs
                Action updateSuggestion = () =>
                {
                    var selectedVariant = variants[cmbPack.SelectedIndex];
                    decimal qtyInBase = selectedVariant.Quantity; // Convert variant unit to base unit

                    if (!string.IsNullOrEmpty(selectedVariant.Unit) && !selectedVariant.Unit.Equals(baseUnit, StringComparison.OrdinalIgnoreCase))
                    {
                        // Simple conversion (assuming same category, e.g. kg -> g)
                        qtyInBase = Services.UnitConverter.ConvertToBase(selectedVariant.Quantity, selectedVariant.Unit, baseUnit);
                    }

                    if (suggestedBaseQty > 0 && qtyInBase > 0)
                    {
                        decimal neededPacks = Math.Ceiling(suggestedBaseQty / qtyInBase);
                        nudQty.Value = neededPacks;
                    }

                    lblTotalInfo.Text = $"Total: {nudQty.Value * qtyInBase:F1} {baseUnit}";
                };

                cmbPack.SelectedIndexChanged += (s, ev) => updateSuggestion();
                nudQty.ValueChanged += (s, ev) =>
                {
                    var selectedVariant = variants[cmbPack.SelectedIndex];
                    decimal qtyInBase = Services.UnitConverter.ConvertToBase(selectedVariant.Quantity, selectedVariant.Unit, baseUnit);
                    lblTotalInfo.Text = $"Total: {nudQty.Value * qtyInBase:F1} {baseUnit}";
                };

                // Initial trigger
                updateSuggestion();

                // Buttons
                Button btnAdd = new Button
                {
                    Text = "Add to Order",
                    Location = new Point(120, 220),
                    Size = new Size(150, 40),
                    BackColor = DeepSeekSuccess,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(280, 220),
                    Size = new Size(100, 40),
                    BackColor = DeepSeekDanger,
                    ForeColor = DeepSeekText,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };

                qtyDialog.Controls.AddRange(new Control[] { lblSuggested, lblStockInfo, lblPack, cmbPack, lblQty, nudQty, lblTotalInfo, btnAdd, btnCancel });

                if (qtyDialog.ShowDialog() == DialogResult.OK)
                {
                    var selectedVariant = variants[cmbPack.SelectedIndex];
                    decimal selectedQty = nudQty.Value;

                    decimal totalBaseQty = Services.UnitConverter.ConvertToBase(selectedVariant.Quantity, selectedVariant.Unit, baseUnit) * selectedQty;

                    // Check if item with same ingredient AND same packaging is already in cart
                    var existingItem = orderCart.FirstOrDefault(item =>
                        item.IngredientId == ingredientId &&
                        item.PackagingVariantId == (selectedVariant.Id == 0 ? null : selectedVariant.Id));

                    if (existingItem != null)
                    {
                        existingItem.Quantity += selectedQty;
                        existingItem.BaseQuantity += totalBaseQty;
                    }
                    else
                    {
                        orderCart.Add(new PurchaseOrderCartItem
                        {
                            IngredientId = ingredientId,
                            IngredientName = ingredientName,
                            PackagingVariantId = selectedVariant.Id == 0 ? null : selectedVariant.Id,
                            VariantName = selectedVariant.VariantName,
                            Quantity = selectedQty,
                            BaseQuantity = totalBaseQty,
                            Unit = baseUnit,
                            SuggestedQuantity = suggestedBaseQty,
                            CurrentStock = currentStock,
                            MinimumStock = minStock,
                            IsCustomQuantity = true,
                            UnitPrice = selectedVariant.Cost
                        });
                    }

                    RefreshOrderCart();
                }
            }
        }

        private void BtnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvOrderCart?.CurrentRow == null) return;

            int index = dgvOrderCart.CurrentRow.Index;
            if (index >= 0 && index < orderCart.Count)
            {
                orderCart.RemoveAt(index);
                RefreshOrderCart();
            }
        }

        private void RefreshOrderCart()
        {
            if (dgvOrderCart == null) return;

            dgvOrderCart.Rows.Clear();
            decimal totalCost = 0;

            foreach (var item in orderCart)
            {
                decimal lineTotal = item.Quantity * item.UnitPrice;
                totalCost += lineTotal;

                string displayQty = $"{item.Quantity:F1} ({item.BaseQuantity:F1} {item.Unit})";

                dgvOrderCart.Rows.Add(
                    item.IngredientId,
                    item.SupplierName,
                    item.IngredientName,
                    displayQty,
                    item.VariantName
                );
            }

            // Count unique suppliers in the cart
            int uniqueSuppliers = orderCart.Select(x => x.SupplierId).Distinct().Count();

            var lblTotalCost = pnlContent?.Controls.Find("lblTotalCost", true).FirstOrDefault() as Label;
            if (lblTotalCost != null)
            {
                lblTotalCost.Text = uniqueSuppliers.ToString();
            }
        }

        private void BtnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (orderCart.Count == 0)
            {
                MessageBox.Show("No items in the order.", "Empty Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var groups = orderCart.GroupBy(item => item.SupplierId).ToList();
                int createdCount = 0;

                foreach (var group in groups)
                {
                    var supplierId = group.Key;

                    var order = new PurchaseOrder
                    {
                        SupplierId = supplierId,
                        CreatedBy = userId,
                        Notes = "Manual Purchase Order",
                        Status = "Pending"
                    };

                    var items = group.Select(item => {
                        decimal baseQtyPerPack = 1;
                        if (item.Quantity > 0)
                        {
                            baseQtyPerPack = item.BaseQuantity / item.Quantity;
                        }

                        string packUnit = item.VariantName.Contains("kg") ? "kg" : "g";

                        return (
                            ingredientId: item.IngredientId,
                            ingredientName: item.IngredientName,
                            boxes: item.Quantity,
                            quantity: item.BaseQuantity,
                            unit: packUnit,
                            boxDisplayName: item.VariantName,
                            boxQuantityPerUnit: baseQtyPerPack,
                            unitPrice: item.UnitPrice,
                            packagingVariantId: item.PackagingVariantId
                        );
                    }).ToList();

                    // Use isolated context for fast background processing
                    using (var isolatedDb = new DatabaseService())
                    {
                        isolatedDb.CreatePurchaseOrder(order, items);
                    }
                    createdCount++;
                }

                MessageBox.Show($"Successfully created {createdCount} Purchase Order(s)!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                orderCart.Clear();
                RefreshOrderCart();
                LoadPurchaseOrders();

                if (tcSupplier != null && tcSupplier.TabPages.Count > 3)
                {
                    tcSupplier.SelectedIndex = 3; // Jump to POs List
                }

                restockQueue.Clear();
                RefreshRestockBadge();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating purchase orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPurchaseOrders()
        {
            if (dgvPurchaseOrders == null) return;
            dgvPurchaseOrders.Rows.Clear();

            try
            {
                var orders = dbService.GetAllPurchaseOrders();
                foreach (var order in orders)
                {
                    int itemCount = order.PurchaseOrderItems?.Count ?? 0;
                    decimal totalQuantity = order.PurchaseOrderItems?.Sum(i => i.QuantityOrdered) ?? 0;

                    int rowIndex = dgvPurchaseOrders.Rows.Add(
                        order.OrderNumber,
                        order.Supplier?.Name ?? "N/A",
                        order.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                        itemCount,
                        $"{totalQuantity:F1} units",
                        order.Status
                    );

                    if (order.Status == "Pending")
                        dgvPurchaseOrders.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekWarning;
                    else if (order.Status == "Received")
                        dgvPurchaseOrders.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekSuccess;
                    else if (order.Status == "Cancelled")
                        dgvPurchaseOrders.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekDanger;
                    else if (order.Status == "Partially Received")
                        dgvPurchaseOrders.Rows[rowIndex].Cells["Status"].Style.ForeColor = Color.FromArgb(20, 184, 166); // Teal
                }
            }
            catch (Exception ex)
            {
                // Unwrap to see the real error in the debug console
                string errorMsg = ex.Message;
                if (ex.InnerException != null) errorMsg += " | " + ex.InnerException.Message;
                System.Diagnostics.Debug.WriteLine($"Error loading purchase orders: {errorMsg}");
            }
        }

        private void FilterPurchaseOrders(string searchText)
        {
            if (dgvPurchaseOrders == null) return;

            foreach (DataGridViewRow row in dgvPurchaseOrders.Rows)
            {
                if (row.IsNewRow) continue;
                string poNumber = row.Cells["Id"].Value?.ToString() ?? "";
                string supplier = row.Cells["Supplier"].Value?.ToString() ?? "";
                bool matches = string.IsNullOrEmpty(searchText) ||
                               poNumber.ToLower().Contains(searchText.ToLower()) ||
                               supplier.ToLower().Contains(searchText.ToLower());
                row.Visible = matches;
            }
        }

        private void FilterPurchaseOrdersByStatus(string status, string searchText)
        {
            if (dgvPurchaseOrders == null) return;

            foreach (DataGridViewRow row in dgvPurchaseOrders.Rows)
            {
                if (row.IsNewRow) continue;
                string rowStatus = row.Cells["Status"].Value?.ToString() ?? "";
                string poNumber = row.Cells["Id"].Value?.ToString() ?? "";
                string supplier = row.Cells["Supplier"].Value?.ToString() ?? "";

                bool matchesStatus = status == "All" || rowStatus == status;
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                     poNumber.ToLower().Contains(searchText.ToLower()) ||
                                     supplier.ToLower().Contains(searchText.ToLower());

                row.Visible = matchesStatus && matchesSearch;
            }
        }

        private void DgvPurchaseOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgvPurchaseOrders!.Columns[e.ColumnIndex].Name;
            string orderNumber = dgvPurchaseOrders.Rows[e.RowIndex].Cells["Id"].Value?.ToString() ?? "";

            var order = dbService.GetAllPurchaseOrders().FirstOrDefault(o => o.OrderNumber == orderNumber);
            if (order == null) return;

            if (columnName == "ReceiveBtn" && (order.Status == "Pending" || order.Status == "Partially Received"))
            {
                // Full receive
                DialogResult result = MessageBox.Show($"Mark Purchase Order #{orderNumber} as Fully Received?\n\nThis will add all remaining ordered items to inventory.",
                    "Confirm Full Receive", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Receive all remaining boxes
                        var receiveData = new Dictionary<int, (decimal Qty, DateTime ExpDate, decimal UnitCost)>();
                        DateTime defaultExpiry = DateTime.Today.AddMonths(6);

                        foreach (var item in order.PurchaseOrderItems)
                        {
                            decimal remainingBoxes = item.BoxesOrdered - item.BoxesReceived;
                            if (remainingBoxes > 0)
                            {
                                // Use the PO's UnitPrice as the default cost
                                receiveData[item.Id] = (remainingBoxes, defaultExpiry, item.UnitPrice);
                            }
                        }

                        dbService.ReceivePurchaseOrderWithBatches(order.Id, receiveData);
                        MessageBox.Show($"Purchase Order #{orderNumber} has been fully received.\nInventory has been updated.",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPurchaseOrders();
                        LoadIngredientsForOrder();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error receiving order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (columnName == "PartialReceiveBtn" && (order.Status == "Pending" || order.Status == "Partially Received"))
            {
                // Partial receive - show dialog to enter quantities
                ShowPartialReceiveDialog(order);
            }
            else if (columnName == "ViewBtn")
            {
                ShowOrderDetails(order);
            }
        }

        private void ShowPartialReceiveDialog(PurchaseOrder order)
        {
            Form dialog = new Form();
            dialog.Text = $"Receive - {order.OrderNumber}";
            dialog.Size = new Size(750, 500); // Made slightly narrower since we removed a column
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.BackColor = DeepSeekSurface;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;

            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5, // Changed from 6 to 5
                RowCount = order.PurchaseOrderItems.Count + 2,
                Padding = new Padding(10),
                BackColor = DeepSeekSurface
            };

            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35)); // Name
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); // Qty
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // NEW COST INPUT
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // Exp Date
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10)); // Info

            tlp.Controls.Add(new Label { Text = "Ingredient", ForeColor = DeepSeekText, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 0, 0);
            tlp.Controls.Add(new Label { Text = "To Receive", ForeColor = DeepSeekText, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 1, 0);

            // ▼▼▼ RENAMED TO UNIT PRICE ▼▼▼
            tlp.Controls.Add(new Label { Text = "Unit Price (₱)", ForeColor = DeepSeekText, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 2, 0);
            // ▲▲▲ END OF RENAME ▲▲▲

            tlp.Controls.Add(new Label { Text = "Expiration Date", ForeColor = DeepSeekText, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 3, 0);
            tlp.Controls.Add(new Label { Text = "Batch", ForeColor = DeepSeekText, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 4, 0);

            var receiveInputs = new Dictionary<int, (NumericUpDown Qty, DateTimePicker ExpDate, NumericUpDown UnitCost)>();
            int row = 1;

            foreach (var item in order.PurchaseOrderItems)
            {
                decimal remainingPacks = item.BoxesOrdered - item.BoxesReceived;

                string packName = $"{item.BoxQuantityPerUnit:F0}{item.BoxUnit} Pack";
                string displayName = $"{item.IngredientName} ({packName})";

                tlp.Controls.Add(new Label { Text = displayName, ForeColor = DeepSeekText, AutoSize = true }, 0, row);

                NumericUpDown nudReceive = new NumericUpDown
                {
                    Minimum = 0,
                    Maximum = remainingPacks,
                    DecimalPlaces = 0,
                    Value = remainingPacks,
                    Increment = 1,
                    Width = 70,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekText
                };
                tlp.Controls.Add(nudReceive, 1, row);

                // ▼▼▼ THE ACTUAL COST INPUT (NOW IN COLUMN 2) ▼▼▼
                NumericUpDown nudActualCost = new NumericUpDown
                {
                    Minimum = 0,
                    Maximum = 100000,
                    DecimalPlaces = 2,
                    Value = item.UnitPrice, // Pre-fill with the estimated PO price
                    Width = 90,
                    BackColor = DeepSeekBg,
                    ForeColor = DeepSeekSuccess
                };
                tlp.Controls.Add(nudActualCost, 2, row);
                // ▲▲▲ END OF COST INPUT ▲▲▲

                DateTimePicker dtpExpiration = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Value = DateTime.Today.AddMonths(6),
                    Width = 110,
                    Enabled = remainingPacks > 0
                };
                tlp.Controls.Add(dtpExpiration, 3, row);

                tlp.Controls.Add(new Label { Text = "New Batch", ForeColor = DeepSeekTextMuted, AutoSize = true }, 4, row);

                receiveInputs[item.Id] = (nudReceive, dtpExpiration, nudActualCost);
                row++;
            }

            Button btnConfirm = new Button
            {
                Text = "Confirm Receive",
                Size = new Size(120, 35),
                BackColor = DeepSeekSuccess,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(120, 35),
                BackColor = DeepSeekDanger,
                ForeColor = DeepSeekText,
                FlatStyle = FlatStyle.Flat
            };

            Panel pnlButtons = new Panel { Height = 50, Dock = DockStyle.Bottom };
            pnlButtons.Controls.Add(btnConfirm);
            pnlButtons.Controls.Add(btnCancel);
            btnConfirm.Location = new Point(330, 10);
            btnCancel.Location = new Point(470, 10);

            dialog.Controls.Add(tlp);
            dialog.Controls.Add(pnlButtons);

            btnConfirm.Click += (s, e) =>
            {
                // ▼▼▼ UPDATE DICTIONARY TO INCLUDE UNIT COST ▼▼▼
                var receiveData = new Dictionary<int, (decimal Qty, DateTime ExpDate, decimal UnitCost)>();
                foreach (var kvp in receiveInputs)
                {
                    if (kvp.Value.Qty.Value > 0)
                    {
                        receiveData[kvp.Key] = (kvp.Value.Qty.Value, kvp.Value.ExpDate.Value, kvp.Value.UnitCost.Value);
                    }
                }
                // ▲▲▲ END OF DICTIONARY UPDATE ▲▲▲

                if (receiveData.Count > 0)
                {
                    try
                    {
                        dbService.ReceivePurchaseOrderWithBatches(order.Id, receiveData);
                        MessageBox.Show($"Receive completed for {order.OrderNumber}!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPurchaseOrders();
                        LoadIngredientsForOrder();
                        dialog.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("No quantities entered to receive.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnCancel.Click += (s, e) => dialog.Close();

            dialog.ShowDialog();
        }

        private void ShowOrderDetails(PurchaseOrder order)
        {
            string details = $"Purchase Order: {order.OrderNumber}\n";
            details += $"Supplier: {order.Supplier?.Name ?? "N/A"}\n";
            details += $"Date: {order.OrderDate:yyyy-MM-dd HH:mm}\n";
            details += $"Status: {order.Status}\n";
            details += "─────────────────────\n";
            details += "Items:\n";

            decimal totalPacks = 0;
            decimal totalCost = 0;

            if (order.PurchaseOrderItems != null)
            {
                foreach (var item in order.PurchaseOrderItems)
                {
                    // Determine if the item has been received, and get the correct pack count
                    bool isReceived = item.BoxesReceived > 0;
                    decimal displayPacks = isReceived ? item.BoxesReceived : item.BoxesOrdered;
                    string packUnit = item.BoxUnit ?? "packs";

                    details += $"• {item.IngredientName}\n";

                    // Show base quantity for reference (e.g., 100g)
                    decimal baseQty = isReceived ? item.QuantityReceived : item.QuantityOrdered;
                    details += $"  Total Qty: {baseQty:F1} {item.Ingredient?.Unit ?? "units"}\n";
                    details += $"  Packs: {displayPacks:F0} {packUnit}\n";

                    // Calculate cost based on PACKS, not base units
                    decimal displayPrice = item.ActualUnitCost > 0 ? item.ActualUnitCost : item.UnitPrice;
                    decimal lineTotal = displayPrice * displayPacks;

                    details += $"  Unit Price (per pack): ₱{displayPrice:N2}\n";
                    details += $"  Total Cost: ₱{lineTotal:N2}\n";

                    totalPacks += displayPacks;
                    totalCost += lineTotal;
                }
            }

            details += "─────────────────────\n";
            details += $"Total Packs: {totalPacks:F0}\n";
            details += $"Total Amount: ₱{totalCost:N2}\n";

            MessageBox.Show(details, "Purchase Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadSuppliers()
        {
            if (dgvSuppliers == null) return;

            dgvSuppliers.Rows.Clear();

            try
            {
                var suppliers = dbService.GetAllSuppliers();
                string searchText = txtSearchSupplier?.Text?.ToLower() ?? "";

                foreach (var supplier in suppliers)
                {
                    if (!string.IsNullOrEmpty(searchText) && !supplier.Name.ToLower().Contains(searchText))
                        continue;

                    int rowIndex = dgvSuppliers.Rows.Add(
                        supplier.Name,
                        supplier.ContactNumber ?? "-",
                        supplier.Email ?? "-",
                        supplier.ItemCategory ?? "-",
                        supplier.IsActive ? "Active" : "Inactive"
                    );

                    // Store the entire supplier object in the row's Tag
                    dgvSuppliers.Rows[rowIndex].Tag = supplier;

                    if (supplier.IsActive)
                    {
                        dgvSuppliers.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekSuccess;
                    }
                    else
                    {
                        dgvSuppliers.Rows[rowIndex].Cells["Status"].Style.ForeColor = DeepSeekDanger;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading suppliers: {ex.Message}");
            }
        }

        private void TxtSearchSupplier_TextChanged(object sender, EventArgs e) => LoadSuppliers();

        private void BtnAddSupplier_Click(object sender, EventArgs e)
        {
            ClearSupplierForm();
            selectedSupplierId = null;
            pnlSupplierForm!.Visible = true;
            txtSupplierName?.Focus();
        }

        private void DgvSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuppliers?.CurrentRow == null)
            {
                selectedSupplierId = null;
                return;
            }

            // Since we removed the ID column, use the row's Tag to store the supplier
            if (dgvSuppliers.CurrentRow.Tag is Supplier supplier)
            {
                selectedSupplierId = supplier.Id;
                System.Diagnostics.Debug.WriteLine($"Selected supplier: {supplier.Name} (ID: {supplier.Id})");
            }
            else
            {
                // Fallback: Try to find the supplier by name
                string supplierName = dgvSuppliers.CurrentRow.Cells["Name"].Value?.ToString();
                if (!string.IsNullOrEmpty(supplierName))
                {
                    var foundSupplier = dbService.GetAllSuppliers().FirstOrDefault(s => s.Name == supplierName);
                    if (foundSupplier != null)
                    {
                        selectedSupplierId = foundSupplier.Id;
                        // Store in Tag for next time
                        dgvSuppliers.CurrentRow.Tag = foundSupplier;
                        System.Diagnostics.Debug.WriteLine($"Found supplier by name: {foundSupplier.Name} (ID: {foundSupplier.Id})");
                    }
                }
            }
        }

        private void BtnEditSelectedSupplier_Click(object sender, EventArgs e)
        {
            // Force selection update
            DgvSuppliers_SelectionChanged(sender, e);

            if (!selectedSupplierId.HasValue)
            {
                MessageBox.Show("Please select a supplier first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var supplier = dbService.GetSupplierById(selectedSupplierId.Value);
                if (supplier != null)
                {
                    txtSupplierName!.Text = supplier.Name;
                    txtSupplierContact!.Text = supplier.ContactNumber ?? "";
                    txtSupplierEmail!.Text = supplier.Email ?? "";
                    txtSupplierAddress!.Text = supplier.Address ?? "";
                    if (supplier.ItemCategory != null)
                        cmbItemCategory!.SelectedItem = supplier.ItemCategory;

                    pnlSupplierForm!.Visible = true;
                    pnlSupplierForm.BringToFront();
                }
                else
                {
                    MessageBox.Show("Supplier not found in database.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    selectedSupplierId = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading supplier: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnToggleSupplierStatus_Click(object sender, EventArgs e)
        {
            // Force selection update
            DgvSuppliers_SelectionChanged(sender, e);

            if (!selectedSupplierId.HasValue)
            {
                MessageBox.Show("Please select a supplier first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dbService.ToggleSupplierStatus(selectedSupplierId.Value);
                LoadSuppliers();
                LoadSupplierIngredientsCache();

                // Refresh the Assign Ingredients tab if visible
                if (tcSupplier != null && tcSupplier.SelectedTab != null && tcSupplier.SelectedTab.Text == "Assign Ingredients")
                {
                    var assignTab = tcSupplier.TabPages["tpAssignIngredients"];
                    if (assignTab != null)
                    {
                        assignTab.Controls.Clear();
                        Panel pnlAssign = CreateAssignIngredientsPanel();
                        assignTab.Controls.Add(pnlAssign);
                    }
                }

                // Clear selection
                selectedSupplierId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error toggling status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName?.Text))
            {
                MessageBox.Show("Supplier name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (selectedSupplierId.HasValue)
                {
                    var supplier = dbService.GetSupplierById(selectedSupplierId.Value);
                    if (supplier != null)
                    {
                        supplier.Name = txtSupplierName.Text;
                        supplier.ContactNumber = txtSupplierContact?.Text;
                        supplier.Email = txtSupplierEmail?.Text;
                        supplier.Address = txtSupplierAddress?.Text;
                        supplier.ItemCategory = cmbItemCategory?.SelectedItem?.ToString();
                        dbService.UpdateSupplier(supplier);
                        MessageBox.Show("Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    var supplier = new Supplier
                    {
                        Name = txtSupplierName.Text,
                        ContactNumber = txtSupplierContact?.Text,
                        Email = txtSupplierEmail?.Text,
                        Address = txtSupplierAddress?.Text,
                        ItemCategory = cmbItemCategory?.SelectedItem?.ToString(),
                        IsActive = true
                    };
                    dbService.AddSupplier(supplier);
                    MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                pnlSupplierForm!.Visible = false;
                ClearSupplierForm();
                LoadSuppliers();
                LoadSupplierCombo();
                LoadSupplierIngredientsCache();

                // Refresh the Assign Ingredients tab
                RefreshAssignIngredientsTab();

                // Refresh the Create Purchase Order tab
                RefreshCreatePurchaseOrderIngredients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAssignIngredientsTab()
        {
            if (tcSupplier == null) return;

            // Find the Assign Ingredients tab
            TabPage? assignTab = null;
            foreach (TabPage tab in tcSupplier.TabPages)
            {
                if (tab.Text == "Assign Ingredients")
                {
                    assignTab = tab;
                    break;
                }
            }

            if (assignTab != null)
            {
                // Clear and recreate the Assign Ingredients panel
                assignTab.Controls.Clear();
                Panel pnlAssign = CreateAssignIngredientsPanel();
                assignTab.Controls.Add(pnlAssign);
            }

            // Also refresh the Create Purchase Order tab ingredients
            RefreshCreatePurchaseOrderIngredients();
        }

        private void ClearSupplierForm()
        {
            if (txtSupplierName != null) txtSupplierName.Text = "";
            if (txtSupplierContact != null) txtSupplierContact.Text = "";
            if (txtSupplierEmail != null) txtSupplierEmail.Text = "";
            if (txtSupplierAddress != null) txtSupplierAddress.Text = "";
            if (cmbItemCategory != null && cmbItemCategory.Items.Count > 0) cmbItemCategory.SelectedIndex = -1;
            selectedSupplierId = null;
        }

        #endregion

        #region TabControl Styling Helper

        private void StyleTabControl(TabControl tabControl)
        {
            // Basic setup
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.ItemSize = new Size(200, 45);
            tabControl.Padding = new Point(0, 0);
            tabControl.Appearance = TabAppearance.Normal;
            tabControl.BackColor = DeepSeekBg;

            // Track hovered tab index (-1 = none)
            int hoveredIndex = -1;

            // ========== PAINT EVENT: draws the dark background behind the tabs ==========
            tabControl.Paint += (sender, e) =>
            {
                TabControl tc = (TabControl)sender!;
                if (tc.TabCount == 0) return;

                // 1. Fill the ENTIRE top strip (left to right) with the dark background color.
                // This instantly kills the white strip on the right side.
                Rectangle headerArea = new Rectangle(0, 0, tc.Width, tc.ItemSize.Height);
                using (SolidBrush bgBrush = new SolidBrush(DeepSeekBg))
                {
                    e.Graphics.FillRectangle(bgBrush, headerArea);
                }

                // 2. Draw a line under the header
                using (Pen bottomPen = new Pen(DeepSeekBorder, 1))
                {
                    e.Graphics.DrawLine(bottomPen, 0, tc.ItemSize.Height - 1, tc.Width, tc.ItemSize.Height - 1);
                }
            };

            // ========== DRAW ITEM EVENT: draws each tab individually ==========
            tabControl.DrawItem += (sender, e) =>
            {
                TabControl tc = (TabControl)sender!;
                Rectangle tabRect = tc.GetTabRect(e.Index);
                bool isSelected = tc.SelectedIndex == e.Index;
                bool isHovered = hoveredIndex == e.Index && !isSelected;

                // Determine colors
                Color backColor;
                Color foreColor;
                Color accentColor;

                if (isSelected)
                {
                    backColor = DeepSeekSurface;
                    foreColor = DeepSeekText;
                    accentColor = DeepSeekAccent;
                }
                else if (isHovered)
                {
                    backColor = DeepSeekHover;
                    foreColor = DeepSeekText;
                    accentColor = DeepSeekBorder;
                }
                else
                {
                    backColor = DeepSeekSidebar;
                    foreColor = DeepSeekTextMuted;
                    accentColor = DeepSeekBorder;
                }

                // Fill tab background
                using (SolidBrush bgBrush = new SolidBrush(backColor))
                {
                    e.Graphics.FillRectangle(bgBrush, tabRect);
                }

                // Draw top accent line
                using (Pen accentPen = new Pen(accentColor, isSelected ? 3 : 1))
                {
                    e.Graphics.DrawLine(accentPen,
                        tabRect.Left + 1, tabRect.Top + 1,
                        tabRect.Right - 1, tabRect.Top + 1);
                }

                // Draw right separator (except last tab)
                if (e.Index < tc.TabCount - 1)
                {
                    using (Pen sepPen = new Pen(DeepSeekBorder, 1))
                    {
                        e.Graphics.DrawLine(sepPen,
                            tabRect.Right - 1, tabRect.Top + 8,
                            tabRect.Right - 1, tabRect.Bottom - 8);
                    }
                }

                // Draw bottom border (highlighted for selected)
                using (Pen bottomPen = new Pen(isSelected ? DeepSeekAccent : DeepSeekBorder, isSelected ? 2 : 1))
                {
                    e.Graphics.DrawLine(bottomPen,
                        tabRect.Left, tabRect.Bottom - 1,
                        tabRect.Right, tabRect.Bottom - 1);
                }

                // Draw tab text
                TextRenderer.DrawText(e.Graphics,
                    tc.TabPages[e.Index].Text,
                    new Font("Segoe UI", 10, isSelected ? FontStyle.Bold : FontStyle.Regular),
                    tabRect,
                    foreColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            // ========== HOVER EFFECTS ==========
            tabControl.MouseMove += (sender, e) =>
            {
                TabControl tc = (TabControl)sender!;
                int newHoveredIndex = -1;

                for (int i = 0; i < tc.TabCount; i++)
                {
                    if (tc.GetTabRect(i).Contains(e.Location))
                    {
                        newHoveredIndex = i;
                        break;
                    }
                }

                if (newHoveredIndex != hoveredIndex)
                {
                    hoveredIndex = newHoveredIndex;
                    tc.Invalidate();
                }
            };

            tabControl.MouseLeave += (sender, e) =>
            {
                if (hoveredIndex != -1)
                {
                    hoveredIndex = -1;
                    tabControl.Invalidate();
                }
            };

            // Redraw on tab switch
            tabControl.SelectedIndexChanged += (sender, e) =>
            {
                tabControl.Invalidate();
            };
        }

        #endregion

        #region Navigation

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            if (productRefreshTimer != null) productRefreshTimer.Stop();
            ShowDashboard();
        }

        private void BtnProduct_Click(object sender, EventArgs e)
        {
            ShowProductManagement();
        }

        private void BtnIngredients_Click(object sender, EventArgs e)
        {
            if (productRefreshTimer != null) productRefreshTimer.Stop();
            ShowIngredientLibrary();
        }

        private void BtnStaff_Click(object sender, EventArgs e)
        {
            if (productRefreshTimer != null) productRefreshTimer.Stop();
            ShowStaffManagement();
        }

        private void BtnSupplier_Click(object sender, EventArgs e)
        {
            if (productRefreshTimer != null) productRefreshTimer.Stop();
            ShowSupplierManagement();
        }

        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            dbService.Dispose();
            base.OnFormClosing(e);
        }

        private class PurchaseOrderCartItem
        {
            public int SupplierId { get; set; }
            public string SupplierName { get; set; } = string.Empty;

            public int IngredientId { get; set; }
            public string IngredientName { get; set; } = string.Empty;

            public int? PackagingVariantId { get; set; }
            public string VariantName { get; set; } = "Bulk";

            public decimal Quantity { get; set; }
            public decimal BaseQuantity { get; set; }

            public string Unit { get; set; } = string.Empty;
            public decimal SuggestedQuantity { get; set; } = 0;
            public decimal CurrentStock { get; set; } = 0;
            public int MinimumStock { get; set; } = 10;
            public bool IsCustomQuantity { get; set; } = false;

            public decimal UnitPrice { get; set; } = 0;
            public decimal TotalPrice { get; set; }

            public decimal ActualUnitCost { get; set; } = 0;
        }

        // ============================================================
        //  RESTOCK QUEUE ITEM
        // ============================================================
        private class RestockQueueItem
        {
            public int IngredientId { get; set; }
            public string IngredientName { get; set; } = string.Empty;
            public int SupplierId { get; set; }
            public string SupplierName { get; set; } = string.Empty;
            public decimal Quantity { get; set; }
            public string Unit { get; set; } = string.Empty;
        }

    }
}