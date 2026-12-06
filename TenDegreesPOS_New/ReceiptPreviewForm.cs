using System;
using System.Drawing;
using System.Windows.Forms;
using TenDegreesPOS_New.Models;
using TenDegreesPOS_New.Services;

namespace TenDegreesPOS_New
{
    public class ReceiptPreviewForm : Form
    {
        private Transaction _transaction;
        private string _cashierName;
        private Action<Transaction> _onPrint;

        // DeepSeek Colors
        private readonly Color DeepSeekBg = Color.FromArgb(25, 27, 31);
        private readonly Color DeepSeekSuccess = Color.FromArgb(16, 185, 129);
        private readonly Color DeepSeekDanger = Color.FromArgb(239, 68, 68);

        public ReceiptPreviewForm(Transaction transaction, string cashierName, Action<Transaction> onPrintAction)
        {
            _transaction = transaction;
            _cashierName = cashierName;
            _onPrint = onPrintAction;

            this.Text = "Receipt Preview";
            this.Size = new Size(460, 850);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = DeepSeekBg;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            SetupUI();
        }

        private void SetupUI()
        {
            // --- Paper Panel ---
            Panel pnlPaper = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(400, 700),
                BackColor = Color.White,
                AutoScroll = true
            };

            pnlPaper.Paint += (s, e) =>
            {
                DrawReceipt(e.Graphics, pnlPaper.Width);
            };

            this.Controls.Add(pnlPaper);

            // --- Buttons ---
            Button btnPrint = new Button
            {
                Text = "🖨️ Save PDF / Print",
                Location = new Point(20, 740),
                Size = new Size(220, 45),
                BackColor = DeepSeekSuccess,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            btnPrint.Click += (s, e) =>
            {
                _onPrint?.Invoke(_transaction);
                this.Close();
            };

            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(250, 740),
                Size = new Size(170, 45),
                BackColor = DeepSeekDanger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(btnPrint);
            this.Controls.Add(btnClose);
        }

        private void DrawReceipt(Graphics g, int width)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit; // Changed for clearer text

            // Fonts
            Font fTitle = new Font("Segoe UI", 18, FontStyle.Bold);
            Font fSubTitle = new Font("Segoe UI", 12, FontStyle.Bold);
            Font fHeader = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fNormal = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fBold = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fLargeTotal = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fItalic = new Font("Segoe UI", 10, FontStyle.Italic);

            Brush brushBlack = Brushes.Black;
            Pen penDashed = new Pen(Color.Black, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            int y = 20;
            int left = 15;
            int right = width - 15;
            int center = width / 2;

            // 1. Header Logo & Text
            DrawStringCentered(g, "TEN DEGREES", fTitle, brushBlack, center, y); y += 30;
            DrawStringCentered(g, "C A F É", fSubTitle, brushBlack, center, y); y += 25;
            DrawStringCentered(g, "Good Coffee. Better Days.", fItalic, brushBlack, center, y); y += 30;

            // 2. Contact Info
            DrawStringCentered(g, "Cotabato St., Batasan Hills, Quezon City", fNormal, brushBlack, center, y); y += 20;
            DrawStringCentered(g, "FB: Ten Degrees Café | 0917 123 4567", fBold, brushBlack, center, y); y += 25;

            // 3. Solid Divider
            g.DrawLine(new Pen(Color.Black, 2), left, y, right, y); y += 15;

            // 4. Order Info
            g.DrawString("Receipt No.", fNormal, brushBlack, left, y);
            g.DrawString($": {_transaction.TransactionNumber}", fNormal, brushBlack, left + 80, y); y += 20;

            g.DrawString("Date", fNormal, brushBlack, left, y);
            g.DrawString($": {_transaction.TransactionDate:MMM dd, yyyy hh:mm tt}", fNormal, brushBlack, left + 80, y); y += 20;

            g.DrawString("Cashier", fNormal, brushBlack, left, y);
            g.DrawString($": {_cashierName}", fNormal, brushBlack, left + 80, y); y += 20;

            // 5. Dashed Divider
            g.DrawLine(penDashed, left, y, right, y); y += 10;

            // 6. Table Header
            g.DrawString("Qty", fHeader, brushBlack, left, y);
            g.DrawString("Item", fHeader, brushBlack, left + 30, y);
            DrawStringRightAligned(g, "Unit Price", fHeader, brushBlack, right - 60, y); // Moved left
            DrawStringRightAligned(g, "Total", fHeader, brushBlack, right, y);
            y += 20;
            g.DrawLine(penDashed, left, y, right, y); y += 10;

            // 7. Items
            var items = _transaction.TransactionItems;
            if (items == null || items.Count == 0)
            {
                var dbService = new DatabaseService();
                items = dbService.GetTransactionById(_transaction.Id)?.TransactionItems;
            }

            if (items != null)
            {
                int maxNameWidth = (right - 60) - (left + 35) - 10; // Calculate available space for name

                foreach (var item in items)
                {
                    string itemName = item.Product?.Name ?? "Unknown";
                    bool isAddOn = string.IsNullOrEmpty(item.Size) && item.UnitPrice < 50;

                    if (!string.IsNullOrEmpty(item.Size)) itemName += $" ({item.Size})";
                    if (isAddOn) itemName = "   + " + itemName;

                    // Truncate long names to prevent overlapping
                    itemName = TruncateText(g, itemName, fNormal, maxNameWidth);

                    g.DrawString(item.Quantity.ToString(), fNormal, brushBlack, left, y);
                    g.DrawString(itemName, fNormal, brushBlack, left + 30, y);
                    DrawStringRightAligned(g, $"₱{item.UnitPrice:N2}", fNormal, brushBlack, right - 60, y);
                    DrawStringRightAligned(g, $"₱{item.TotalPrice:N2}", fNormal, brushBlack, right, y);
                    y += 22;
                }
            }

            // 8. Totals Section
            y += 5;
            g.DrawLine(penDashed, left, y, right, y); y += 15;

            // Use the exact values saved in the database by the cashier
            decimal displaySubtotal = _transaction.SubTotal;
            decimal displayDiscount = _transaction.Discount;
            decimal displayTax = _transaction.Tax;
            decimal displayTotal = _transaction.Total;

            g.DrawString("Subtotal:", fNormal, brushBlack, right - 180, y);
            DrawStringRightAligned(g, $"₱{displaySubtotal:N2}", fNormal, brushBlack, right, y); y += 20;

            if (displayDiscount > 0)
            {
                g.DrawString("Discount:", fNormal, brushBlack, right - 180, y);
                DrawStringRightAligned(g, $"-₱{displayDiscount:N2}", fNormal, brushBlack, right, y); y += 20;
            }

            g.DrawString("VAT (12%):", fNormal, brushBlack, right - 180, y);
            DrawStringRightAligned(g, $"₱{displayTax:N2}", fNormal, brushBlack, right, y); y += 25;

            g.DrawString("Total:", fLargeTotal, brushBlack, right - 180, y);
            DrawStringRightAligned(g, $"₱{displayTotal:N2}", fLargeTotal, brushBlack, right, y); y += 30;

            // 9. Payment Details
            g.DrawLine(penDashed, left, y, right, y); y += 15;

            g.DrawString("Payment Method:", fNormal, brushBlack, left, y);
            DrawStringRightAligned(g, _transaction.PaymentMethod, fNormal, brushBlack, right, y); y += 20;

            if (_transaction.PaymentMethod == "GCash" || _transaction.PaymentMethod == "Hybrid")
            {
                g.DrawString("Reference No.:", fNormal, brushBlack, left, y);
                DrawStringRightAligned(g, _transaction.GcashReferenceNumber ?? "N/A", fNormal, brushBlack, right, y); y += 20;
            }
            else if (_transaction.PaymentMethod == "Cash")
            {
                g.DrawString("Amount Paid:", fNormal, brushBlack, left, y);
                DrawStringRightAligned(g, $"₱{_transaction.AmountPaid:N2}", fNormal, brushBlack, right, y); y += 20;
                g.DrawString("Change:", fNormal, brushBlack, left, y);
                DrawStringRightAligned(g, $"₱{_transaction.Change:N2}", fNormal, brushBlack, right, y); y += 20;
            }

            // 10. Footer
            y += 10;
            g.DrawLine(new Pen(Color.Black, 2), left, y, right, y); y += 20;

            DrawStringCentered(g, "Thank you for visiting Ten Degrees Café!", new Font("Segoe UI", 11, FontStyle.Bold | FontStyle.Italic), brushBlack, center, y); y += 25;
            DrawStringCentered(g, "Come back soon!", fItalic, brushBlack, center, y); y += 30;
        }

        // Helper to truncate text that exceeds the column width
        private string TruncateText(Graphics g, string text, Font font, int maxWidth)
        {
            if (g.MeasureString(text, font).Width <= maxWidth)
                return text;

            for (int i = text.Length - 1; i > 0; i--)
            {
                string truncated = text.Substring(0, i) + "...";
                if (g.MeasureString(truncated, font).Width <= maxWidth)
                    return truncated;
            }
            return "...";
        }

        private void DrawStringCentered(Graphics g, string text, Font font, Brush brush, int centerX, int y)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, centerX - (size.Width / 2), y);
        }

        private void DrawStringRightAligned(Graphics g, string text, Font font, Brush brush, int rightX, int y)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, brush, rightX - size.Width, y);
        }
    }
}