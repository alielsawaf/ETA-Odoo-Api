using Green;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Management_Seles.Tools
{
    public class SelectRowChangeEventArgs : EventArgs
    {
        public int SelectedIndex { get; set; }

        public object SelectedItem { get; set; }

    }
    public class TextWithGrid : GreenTextBox, IMessageFilter
    {
        frmTextSearchGrid frm;
        public event EventHandler<SelectRowChangeEventArgs> SelectRow;
        public virtual void OnSelectRow(object sender, SelectRowChangeEventArgs e)
        {
            GetTextAfertSelected(e.SelectedIndex);
        }

        private void GetTextAfertSelected(int indexRow)
        {
            if (frm.dgv.RowCount == 0) return;
            if (indexRow < 0)
            {
                return;
            }
            SearchInternal = true;
            if (columns != null && columns.Length > 0)
            {
                var text = frm.dgv.Rows[indexRow].Cells[0].Value;
                this.Text = text.ToString();
            }
            SearchInternal = false;
            DropDawnListOpen = false;

        }

        public virtual void OnSearch(object sender, EventArgs e)
        {

        }
        public event EventHandler Search;
        public bool DropDawnListOpen
        {
            get => dropDawnListOpen;
            set
            {
                dropDawnListOpen = value;
                if (value && DataSource != null)
                {
                    SetLocationFormShow();
                    frm.Show();
                }
                else
                {
                    frm.Hide();
                }
            }
        }
        public TextWithGrid()
        {
            Search = OnSearch;
            SelectRow = OnSelectRow;
            this.SuspendLayout();
            frm = new frmTextSearchGrid();
            frm.dgv.AutoGenerateColumns = false;

            frm.dgv.CellClick += Cms_Click;
            frm.dgv.KeyDown += Dgv_KeyDown;
            this.KeyDown += TextWithGrid_KeyDown;
            this.Click += TextWithGrid_Click;
            //frm.list.SelectedIndexChanged += List_SelectedIndexChanged;
            frm.StartPosition = FormStartPosition.Manual;

            //this.FindForm().LocationChanged += TextBoxEx_LocationChanged;
            Application.AddMessageFilter(this);

            this.ResumeLayout();
        }

        private void TextWithGrid_Click(object sender, EventArgs e)
        {
            if (SelectedItem != null && !DropDawnListOpen)
            {
                this.Select(0, Text.Length);
                return;
            }
        }

        private void TextWithGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                WhenSelected();
        }

        private void Dgv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                WhenSelected();

            }
            if (e.KeyCode == Keys.Escape)
                DropDawnListOpen = false;

        }

        public bool PreFilterMessage(ref Message m)
        {
            if (!frm.dgv.ContainsFocus)
            {
                switch (m.Msg)
                {
                    case 0x0201:
                    case 0x0204:

                        DropDawnListOpen = false; return false;
                    default:
                        break;
                }
            }
            return false;
        }


        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            if (frm.dgv.ContainsFocus)
            {
                return;
            }
            if (!this.ContainsFocus)
            {
                DropDawnListOpen = false;
            }
            if (!frm.dgv.ContainsFocus)
            {
                DropDawnListOpen = false;
            }

        }

        private void Cms_Click(object sender, DataGridViewCellEventArgs e)
        {

            WhenSelected();
        }

        public void WhenSelected()
        {
            if (frm.dgv.RowCount == 0)
            {
                DropDawnListOpen = false;
                SelectedItem = null;

                return;
            }
            else
            {

                try
                {


                    DropDawnListOpen = false;


                    SelectRow(this, new SelectRowChangeEventArgs { SelectedIndex = frm.dgv.CurrentRow.Index, SelectedItem = frm.dgv.CurrentRow.DataBoundItem });
                    SelectedItem = frm.dgv.CurrentRow.DataBoundItem;
                    var rowindex = frm.dgv.CurrentCell.RowIndex + 1;

                }
                catch (Exception)
                {

                    SelectRow(this, new SelectRowChangeEventArgs { SelectedIndex = -1, SelectedItem = null });
                }

            }



        }
        public object SelectedItem
        {
            get => selectedItem;
            set
            {

                selectedItem = value;
                if (value is null)
                {
                    SelectRow(this, new SelectRowChangeEventArgs { SelectedIndex = -1, SelectedItem = null });
                }
                else
                {
                    var dt = frm.dgv.DataSource as IList;


                    var item = dt.Cast<object>().FirstOrDefault(i => i == value);
                    if (item is null)
                    {
                        item = dt.Cast<object>().FirstOrDefault(i => i.ToString() == value.ToString());

                    }
                    if (item is null)
                    {
                        SelectRow(this, new SelectRowChangeEventArgs { SelectedIndex = -1, SelectedItem = null });
                        return;
                    }
                    var index = dt.Cast<object>().IndexOf(item);


                    GetTextAfertSelected(index);
                    SelectRow(this, new SelectRowChangeEventArgs { SelectedIndex = index, SelectedItem = item });


                }
            }
        }
        bool SearchInternal = false;
        protected override void OnTextChanged(EventArgs e)
        {
            if (SearchInternal) return;
            if (string.IsNullOrWhiteSpace(Text))
            {

                SelectedItem = null;
            }

            if (Text.Length == 1 && Text.StartsWith("") && !DropDawnListOpen)
            {
                DropDawnListOpen = true;
                return;
            }
            Search(this, null);

            if (string.IsNullOrEmpty(Text))
            {
                DropDawnListOpen = false;

                return;
            }
            if (!DropDawnListOpen)
            {
                DropDawnListOpen = true;
            }

            base.OnTextChanged(e);


        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);


            if (!frm.dgv.Focused)
            {
                DropDawnListOpen = false;
            }
        }





        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4 && !DropDawnListOpen)
            {

                DropDawnListOpen = true;

                return;
            }
            if (e.KeyCode == Keys.Down && frm.Visible)
            {

                if (frm.dgv.DataSource != null)
                {
                    frm.dgv.Focus();


                    try
                    {
                        var rowindex = frm.dgv.CurrentCell.RowIndex + 1;
                        frm.dgv.ClearSelection();
                        frm.dgv.Rows[rowindex].Selected = true;
                        frm.dgv.Rows[rowindex].Cells[0].Selected = true;

                    }
                    catch
                    {

                    }
                }
            }
            if (e.KeyCode == Keys.Up && frm.Visible)
            {

                if (frm.dgv.DataSource != null)
                {
                    frm.dgv.Focus();


                    try
                    {
                        var rowindex = frm.dgv.CurrentCell.RowIndex - 1;
                        frm.dgv.ClearSelection();
                        frm.dgv.Rows[rowindex].Selected = true;
                        frm.dgv.Rows[rowindex].Cells[0].Selected = true;

                    }
                    catch
                    {

                    }
                }
            }
            if (e.KeyCode == Keys.Enter && frm.Visible)
            {
                Cms_Click(null, null);
            }
            base.OnKeyDown(e);

        }

        private void SetLocationFormShow()
        {
            Point locationOnForm = this.RectangleToScreen(this.DisplayRectangle).Location;
            frm.Owner = FindForm();
            frm.RightToLeft = RightToLeft.Yes;
            frm.RightToLeftLayout = true;


            frm.Width = frm.Width < this.Width ? this.Width : frm.Width;
            frm.Height = frm.Height < 130 ? 130 : frm.Height;


            frm.Location = new Point(locationOnForm.X - ((frm.Width - this.Width) / 2), locationOnForm.Y + this.Height);

            try
            {

                FindForm().LocationChanged += (ss, ed) =>
                {
                    Point locationOnForm2 = this.RectangleToScreen(this.DisplayRectangle).Location;
                    frm.Location = new Point(locationOnForm2.X, locationOnForm2.Y + this.Height);
                };


            }
            catch
            {


            }
        }

        private bool dropDawnListOpen;
        private DataGridViewColumn[] columns;
        private object selectedItem;


        public object CurrentRow { get => frm.dgv.CurrentRow.DataBoundItem; }


        public DataGridViewColumn[] Columns
        {
            get => columns; set
            {
                columns = value;
                if (frm != null && columns != null)
                {

                    frm.dgv.Columns.Clear();
                    foreach (var item in value)
                    {

                        item.CellTemplate = new DataGridViewTextBoxCell();
                        frm.dgv.Columns.Add(item);
                    }

                }
            }
        }

        public object DataSource
        {
            get { return frm.dgv.DataSource; }
            set
            {
                if (value == null)
                {
                    frm.dgv.DataSource = null;
                    SelectedItem = null;
                    return;
                }

                frm.dgv.DataSource = value;

            }
        }


    }

}
