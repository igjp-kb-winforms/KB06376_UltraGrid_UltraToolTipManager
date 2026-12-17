using Infragistics.Win.UltraWinGrid;
using Infragistics.Win.UltraWinToolTip;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KB6376_SampleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ultraGrid1.DataSource = GetData();
        }

        private DataTable GetData()
        {
            DataTable dt = new DataTable();

            // Columns
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("FamilyName", typeof(String));
            dt.Columns.Add("GivenName", typeof(String));
            dt.Columns.Add("Prefecture", typeof(String));
            dt.Columns.Add("City", typeof(String));

            // Rows
            dt.Rows.Add(new object[] { 1, "田沢", "泰三", "新潟県", "新潟市西蒲区" });
            dt.Rows.Add(new object[] { 2, "玉木", "裕美子", "宮城県", "登米市" });
            dt.Rows.Add(new object[] { 3, "稲垣", "幸男", "鳥取県", "八頭郡八頭町" });
            dt.Rows.Add(new object[] { 4, "石橋", "幸春", "福井県", "越前市" });
            dt.Rows.Add(new object[] { 5, "小柳", "穂香", "大分県", "豊後大野市" });
            dt.Rows.Add(new object[] { 6, "池上", "一憲", "埼玉県", "北本市" });
            dt.Rows.Add(new object[] { 7, "安東", "俊光", "和歌山県", "岩出市" });
            dt.Rows.Add(new object[] { 8, "梅原", "雅之", "栃木県", "下野市" });
            dt.Rows.Add(new object[] { 9, "栗林", "季衣", "山形県", "最上郡戸沢村" });
            dt.Rows.Add(new object[] { 10, "岸本", "治虫", "岩手県", "下閉伊郡山田町" });

            // Primary key
            dt.PrimaryKey = new DataColumn[] { dt.Columns["ID"] };

            return dt;
        }

        private void ultraGrid1_InitializeLayout(object sender, Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs e)
        {
            // UltraGridのデフォルトのツールチップを無効にする。
            e.Layout.Override.TipStyleCell = TipStyle.Hide;
        }

        // UltraGridのMouseEnterElementでUltraTooltipManagerを設定・表示する。
        private void ultraGrid1_MouseEnterElement(object sender, Infragistics.Win.UIElementEventArgs e)
        {
            UltraGrid grid = sender as UltraGrid;

            if (e.Element is CellUIElement)
            {
                UltraGridCell MousedOverCell = ((CellUIElement)e.Element).Cell;

                UltraToolTipInfo info = new UltraToolTipInfo();
                info.ToolTipTextFormatted = String.Format(
                    "<font face=\"{0}\">{1}</font>",
                    "HGS創英角ﾎﾟｯﾌﾟ体",
                    MousedOverCell.Value.ToString());

                ultraToolTipManager1.SetUltraToolTip(e.Element.Control, info);
                Point showPoint = Cursor.Position;
                ultraToolTipManager1.ShowToolTip(e.Element.Control, showPoint);
            }

        }

        // UltraGridのMouseLeaveElementでUltraTooltipManagerを非表示にする。
        private void ultraGrid1_MouseLeaveElement(object sender, Infragistics.Win.UIElementEventArgs e)
        {
            ultraToolTipManager1.HideToolTip();
        }
    }
}
