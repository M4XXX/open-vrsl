#if !COMPILER_UDONSHARP && UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace VRSL.EditorScripts
{
    /// <summary>Writes the DMX patch list as an A4 PDF table, without a printer driver or platform libraries.</summary>
    public static class VRSL_PatchPdfWriter
    {
        const int RowsPerPage = 36;
        const float RowHeight = 20f, Left = 30f, Top = 780f, FontSize = 10f;
        static readonly string[] Headers = { "ID", "Fixture Name", "Fixture Type", "Universe", "Address" };
        static readonly float[] Widths = { 40f, 255f, 130f, 55f, 55f };

        public static void Write(string path, string title, IList<string[]> rows)
        {
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(rows.Count / (float)RowsPerPage));
            var objects = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>" };

            var kids = new StringBuilder();
            for(int p = 0; p < pageCount; p++) { kids.Append(4 + p * 2).Append(" 0 R "); }
            objects.Add("<< /Type /Pages /Count " + pageCount + " /Kids [ " + kids + "] >>");
            objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");

            for(int p = 0; p < pageCount; p++)
            {
                string content = PageContent(title, rows, p, pageCount);
                objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents " + (5 + p * 2) + " 0 R >>");
                objects.Add("<< /Length " + content.Length + " >>\nstream\n" + content + "\nendstream");
            }

            // Everything below is Latin-1, so string lengths and byte offsets are the same.
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int>();
            for(int i = 0; i < objects.Count; i++)
            {
                offsets.Add(pdf.Length);
                pdf.Append(i + 1).Append(" 0 obj\n").Append(objects[i]).Append("\nendobj\n");
            }
            int xref = pdf.Length;
            pdf.Append("xref\n0 ").Append(objects.Count + 1).Append("\n0000000000 65535 f \n");
            foreach(int offset in offsets) { pdf.Append(offset.ToString("D10")).Append(" 00000 n \n"); }
            pdf.Append("trailer\n<< /Size ").Append(objects.Count + 1).Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF\n");

            File.WriteAllBytes(path, Encoding.GetEncoding(28591).GetBytes(pdf.ToString()));
        }

        static string PageContent(string title, IList<string[]> rows, int page, int pageCount)
        {
            var sb = new StringBuilder();
            Text(sb, Left, Top + 20f, 14f, title);

            float y = Top - RowHeight;
            sb.Append("0.8 g ").Append(N(Left)).Append(' ').Append(N(y)).Append(' ').Append(N(TableWidth())).Append(' ').Append(N(RowHeight)).Append(" re f 0 g\n");
            Row(sb, y, Headers);
            for(int i = page * RowsPerPage; i < Mathf.Min(rows.Count, (page + 1) * RowsPerPage); i++)
            {
                y -= RowHeight;
                Row(sb, y, rows[i]);
            }
            Text(sb, 290f, 20f, FontSize, (page + 1) + " / " + pageCount);
            return sb.ToString();
        }

        static void Row(StringBuilder sb, float y, string[] cells)
        {
            float x = Left;
            for(int c = 0; c < Widths.Length; c++)
            {
                sb.Append(N(x)).Append(' ').Append(N(y)).Append(' ').Append(N(Widths[c])).Append(' ').Append(N(RowHeight)).Append(" re S\n");
                int maxChars = Mathf.FloorToInt(Widths[c] / (FontSize * 0.55f));
                string cell = cells[c] ?? "";
                Text(sb, x + 4f, y + 6f, FontSize, cell.Length > maxChars ? cell.Substring(0, maxChars - 3) + "..." : cell);
                x += Widths[c];
            }
        }

        static float TableWidth()
        {
            float total = 0f;
            foreach(float w in Widths) { total += w; }
            return total;
        }

        static void Text(StringBuilder sb, float x, float y, float size, string text)
        {
            sb.Append("BT /F1 ").Append(N(size)).Append(" Tf ").Append(N(x)).Append(' ').Append(N(y)).Append(" Td (").Append(Escape(text)).Append(") Tj ET\n");
        }

        static string Escape(string text)
        {
            var sb = new StringBuilder();
            foreach(char ch in text)
            {
                if(ch == '(' || ch == ')' || ch == '\\') { sb.Append('\\').Append(ch); }
                else if(ch < ' ') { sb.Append(' '); }
                else { sb.Append(ch > 255 ? '?' : ch); }
            }
            return sb.ToString();
        }

        static string N(float value) { return value.ToString("0.##", CultureInfo.InvariantCulture); }
    }
}
#endif
