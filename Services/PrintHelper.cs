using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace CarRentalManagementSystem
{
    /// <summary>One line of a printed document (contract, invoice, receipt).</summary>
    public class DocItem
    {
        public string Kind;      // Section, Row, Paragraph, Total, Spacer, Signatures
        public string A;
        public string B;
        public DocItem(string kind, string a, string b) { Kind = kind; A = a; B = b; }
    }

    /// <summary>Collects the lines of a document. PrintHelper draws them.</summary>
    public class DocumentBuilder
    {
        public string Title = "";
        public string DocumentNo = "";
        public readonly List<DocItem> Items = new List<DocItem>();

        public DocumentBuilder(string title, string documentNo) { Title = title; DocumentNo = documentNo; }
        public void Section(string heading) { Items.Add(new DocItem("Section", heading, "")); }
        public void Row(string label, string value) { Items.Add(new DocItem("Row", label, value)); }
        public void Paragraph(string text) { Items.Add(new DocItem("Paragraph", text, "")); }
        public void Total(string label, string value) { Items.Add(new DocItem("Total", label, value)); }
        public void Spacer() { Items.Add(new DocItem("Spacer", "", "")); }
        public void Signatures(string left, string right) { Items.Add(new DocItem("Signatures", left, right)); }
    }

    /// <summary>Print preview + printing for tables (reports) and documents. Uses PrintDocument / PrintPreviewDialog.</summary>
    public static class PrintHelper
    {
        private static readonly Color Navy = Color.FromArgb(15, 32, 68);
        private static readonly Color Blue = Color.FromArgb(37, 99, 235);

        public static string Company()
        {
            return new SettingsRepository().GetText("CompanyName", "Car Rental Company");
        }

        public static void PreviewTable(IWin32Window owner, string title, string subtitle, DataTable table)
        {
            TablePrinter p = new TablePrinter(title, subtitle, table);
            Show(owner, p.Build(), title);
        }

        public static void PreviewDocument(IWin32Window owner, DocumentBuilder doc)
        {
            DocPrinter p = new DocPrinter(doc);
            Show(owner, p.Build(), doc.Title);
        }

        /// <summary>Sends the table straight to the printer (the user chooses the printer first).</summary>
        public static void PrintTable(string title, string subtitle, DataTable table)
        {
            using (PrintDialog dlg = new PrintDialog())
            {
                PrintDocument doc = new TablePrinter(title, subtitle, table).Build();
                dlg.Document = doc;
                if (dlg.ShowDialog() == DialogResult.OK) doc.Print();
            }
        }

        private static void Show(IWin32Window owner, PrintDocument doc, string title)
        {
            using (PrintPreviewDialog dlg = new PrintPreviewDialog())
            {
                dlg.Document = doc;
                dlg.Text = "Print Preview - " + title;
                dlg.Width = 1000;
                dlg.Height = 760;
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.UseAntiAlias = true;
                dlg.ShowDialog(owner);
            }
        }

        public static string ToCsv(DataTable table)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(Csv(table.Columns[i].ColumnName));
            }
            sb.AppendLine();
            foreach (DataRow r in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(Csv(Format(r[i])));
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string Csv(string v)
        {
            if (v.Contains(",") || v.Contains("\"") || v.Contains("\n")) return "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }

        public static string Format(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is decimal) return ((decimal)value).ToString("N2");
            if (value is double) return ((double)value).ToString("N2");
            if (value is DateTime)
            {
                DateTime d = (DateTime)value;
                return d.TimeOfDay == TimeSpan.Zero ? d.ToString("yyyy-MM-dd") : d.ToString("yyyy-MM-dd HH:mm");
            }
            return Convert.ToString(value);
        }

        private static void DrawHeaderBand(Graphics g, RectangleF area, string title, string right, ref float y)
        {
            RectangleF band = new RectangleF(area.Left, y, area.Width, 58);
            using (LinearGradientBrush br = new LinearGradientBrush(band, Navy, Blue, 0f))
                g.FillRectangle(br, band);
            using (Font f1 = new Font("Segoe UI", 15F, FontStyle.Bold))
            using (Font f2 = new Font("Segoe UI", 9F))
            using (StringFormat far = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString(Company(), f1, Brushes.White, area.Left + 12, y + 6);
                g.DrawString(title, f2, Brushes.White, area.Left + 14, y + 35);
                g.DrawString(right, f2, Brushes.White, new RectangleF(area.Left, y + 22, area.Width - 12, 20), far);
            }
            y += 70;
        }

        // ============================ table printer ============================
        private class TablePrinter
        {
            private readonly string _title, _subtitle;
            private readonly DataTable _table;
            private int _row, _page;
            private float[] _widths;

            public TablePrinter(string title, string subtitle, DataTable table) { _title = title; _subtitle = subtitle; _table = table; }

            public PrintDocument Build()
            {
                PrintDocument d = new PrintDocument();
                d.DocumentName = _title;
                d.DefaultPageSettings.Landscape = _table.Columns.Count > 6;
                d.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
                d.BeginPrint += delegate { _row = 0; _page = 0; _widths = null; };
                d.PrintPage += OnPrintPage;
                return d;
            }

            private void OnPrintPage(object sender, PrintPageEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF area = e.MarginBounds;
                _page++;
                float y = area.Top;

                DrawHeaderBand(g, area, _title, "Printed " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), ref y);

                using (Font fSub = new Font("Segoe UI", 9.5F, FontStyle.Italic))
                using (Font fHead = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (Font fCell = new Font("Segoe UI", 9F))
                using (Font fFoot = new Font("Segoe UI", 8F))
                using (StringFormat clip = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
                using (StringFormat clipR = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Far })
                using (Brush grey = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (Brush headBack = new SolidBrush(Color.FromArgb(226, 232, 240)))
                using (Brush altBack = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (Pen line = new Pen(Color.FromArgb(203, 213, 225)))
                {
                    if (!string.IsNullOrEmpty(_subtitle))
                    {
                        g.DrawString(_subtitle, fSub, grey, area.Left, y);
                        y += 22;
                    }

                    if (_widths == null) _widths = MeasureColumns(g, fHead, fCell, area.Width);

                    float rowH = 22;
                    // column header
                    float x = area.Left;
                    g.FillRectangle(headBack, area.Left, y, area.Width, rowH);
                    for (int c = 0; c < _table.Columns.Count; c++)
                    {
                        RectangleF cell = new RectangleF(x + 3, y, _widths[c] - 6, rowH);
                        g.DrawString(_table.Columns[c].ColumnName, fHead, Brushes.Black, cell, IsNumber(c) ? clipR : clip);
                        x += _widths[c];
                    }
                    y += rowH;
                    g.DrawLine(line, area.Left, y, area.Right, y);

                    float bottom = area.Bottom - 24;
                    while (_row < _table.Rows.Count && y + rowH <= bottom)
                    {
                        x = area.Left;
                        if (_row % 2 == 1) g.FillRectangle(altBack, area.Left, y, area.Width, rowH);
                        for (int c = 0; c < _table.Columns.Count; c++)
                        {
                            RectangleF cell = new RectangleF(x + 3, y, _widths[c] - 6, rowH);
                            g.DrawString(Format(_table.Rows[_row][c]), fCell, Brushes.Black, cell, IsNumber(c) ? clipR : clip);
                            x += _widths[c];
                        }
                        y += rowH;
                        _row++;
                    }
                    g.DrawLine(line, area.Left, y, area.Right, y);

                    bool more = _row < _table.Rows.Count;
                    if (!more) g.DrawString("Total records: " + _table.Rows.Count, fHead, Brushes.Black, area.Left, y + 6);

                    g.DrawString("Page " + _page, fFoot, grey, area.Right - 50, area.Bottom - 12);
                    g.DrawString("Printed by " + (Session.CurrentUser == null ? "-" : Session.CurrentUser.FullName), fFoot, grey, area.Left, area.Bottom - 12);
                    e.HasMorePages = more;
                }
            }

            private bool IsNumber(int c)
            {
                Type t = _table.Columns[c].DataType;
                return t == typeof(decimal) || t == typeof(double) || t == typeof(int) || t == typeof(long) || t == typeof(short);
            }

            private float[] MeasureColumns(Graphics g, Font head, Font cell, float totalWidth)
            {
                int n = _table.Columns.Count;
                float[] w = new float[n];
                float sum = 0;
                for (int c = 0; c < n; c++)
                {
                    float max = g.MeasureString(_table.Columns[c].ColumnName, head).Width;
                    for (int r = 0; r < Math.Min(_table.Rows.Count, 200); r++)
                        max = Math.Max(max, g.MeasureString(Format(_table.Rows[r][c]), cell).Width);
                    w[c] = Math.Min(max + 14, 260);
                    sum += w[c];
                }
                float scale = sum <= 0 ? 1 : totalWidth / sum;
                for (int c = 0; c < n; c++) w[c] *= scale;
                return w;
            }
        }

        // ============================ document printer ============================
        private class DocPrinter
        {
            private readonly DocumentBuilder _doc;
            private int _index, _page;

            public DocPrinter(DocumentBuilder doc) { _doc = doc; }

            public PrintDocument Build()
            {
                PrintDocument d = new PrintDocument();
                d.DocumentName = _doc.Title;
                d.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                d.BeginPrint += delegate { _index = 0; _page = 0; };
                d.PrintPage += OnPrintPage;
                return d;
            }

            private void OnPrintPage(object sender, PrintPageEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                RectangleF area = e.MarginBounds;
                _page++;
                float y = area.Top;
                DrawHeaderBand(g, area, _doc.Title, _doc.DocumentNo, ref y);

                using (Font fSection = new Font("Segoe UI", 10.5F, FontStyle.Bold))
                using (Font fLabel = new Font("Segoe UI", 9.5F))
                using (Font fValue = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (Font fTotal = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (Font fSmall = new Font("Segoe UI", 8.5F))
                using (Brush grey = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (Brush sectionBack = new SolidBrush(Color.FromArgb(226, 232, 240)))
                using (Pen line = new Pen(Color.FromArgb(148, 163, 184)))
                using (StringFormat far = new StringFormat { Alignment = StringAlignment.Far })
                {
                    float bottom = area.Bottom - 30;
                    while (_index < _doc.Items.Count)
                    {
                        DocItem it = _doc.Items[_index];
                        float need = it.Kind == "Section" ? 30 : it.Kind == "Spacer" ? 12 : it.Kind == "Signatures" ? 70 : it.Kind == "Total" ? 34 : 22;
                        float paraH = 0;
                        if (it.Kind == "Paragraph")
                        {
                            paraH = g.MeasureString(it.A, fSmall, (int)area.Width).Height + 6;
                            need = paraH;
                        }
                        if (y + need > bottom && y > area.Top + 80) { e.HasMorePages = true; break; }

                        switch (it.Kind)
                        {
                            case "Section":
                                g.FillRectangle(sectionBack, area.Left, y, area.Width, 24);
                                g.DrawString(it.A, fSection, Brushes.Black, area.Left + 8, y + 3);
                                y += 30;
                                break;
                            case "Row":
                                g.DrawString(it.A, fLabel, grey, area.Left + 8, y);
                                g.DrawString(it.B, fValue, Brushes.Black, new RectangleF(area.Left + 200, y, area.Width - 208, 22));
                                y += 22;
                                break;
                            case "Paragraph":
                                g.DrawString(it.A, fSmall, grey, new RectangleF(area.Left, y, area.Width, paraH));
                                y += paraH;
                                break;
                            case "Total":
                                g.DrawLine(line, area.Left, y, area.Right, y);
                                g.DrawString(it.A, fTotal, Brushes.Black, area.Left + 8, y + 6);
                                g.DrawString(it.B, fTotal, Brushes.Black, new RectangleF(area.Left, y + 6, area.Width - 8, 26), far);
                                y += 34;
                                break;
                            case "Spacer":
                                y += 12;
                                break;
                            case "Signatures":
                                y += 40;
                                g.DrawLine(line, area.Left + 10, y, area.Left + 230, y);
                                g.DrawLine(line, area.Right - 230, y, area.Right - 10, y);
                                g.DrawString(it.A, fSmall, grey, area.Left + 10, y + 4);
                                g.DrawString(it.B, fSmall, grey, area.Right - 230, y + 4);
                                y += 30;
                                break;
                        }
                        _index++;
                    }
                    g.DrawString("Page " + _page + "   |   Printed " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " by " +
                                 (Session.CurrentUser == null ? "-" : Session.CurrentUser.FullName), fSmall, grey, area.Left, area.Bottom - 14);
                }
            }
        }
    }
}
