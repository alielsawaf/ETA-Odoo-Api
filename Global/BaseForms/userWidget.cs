using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Books.UI.FormsBase
{
    //[Designer("System.Windows.Forms.Design.ParentControlDesigner, System.Design", typeof(IDesigner))]
    public partial class userWidget : UserControl
    {
        public userWidget()
        {
            InitializeComponent();
        }
      
        public  string Tital { get => label1.Text; set => label1.Text = value; }
        public Font TitalFont { get => label1.Font; set => label1.Font = value; }   
        public  string Value { get => label2.Text; set => label2.Text = value; }
        public Font ValuelFont { get => label2.Font; set => label2.Font = value; }
        public Color ValueForeColor { get => label2.ForeColor; set => label2.ForeColor = value; }
        public Color TitaForeColor { get => label1.ForeColor; set => label1.ForeColor = value; }

        public override Color ForeColor { get => base.ForeColor; set { base.ForeColor = value; greenShapes2.ForeColor = value; } }
       
        public int Radius { get => greenShapes1.Radius; set => greenShapes1.Radius = value; }
     
        public Color BackgroundColor { get => greenShapes1.BackgroundColor; set => greenShapes1.BackgroundColor = value; }
        public Color BackgroundColorText { get => greenShapes2.BackgroundColor; set => greenShapes2.BackgroundColor = value; }
        public Color BorderColor { get => greenShapes1.BorderColor; set => greenShapes1.BorderColor = value; }
        public int BorderWidth { get => greenShapes1.BorderWidth; set => greenShapes1.BorderWidth = value; }
        public float IconSize { get => greenIconAwesome1.IconSize; set => greenIconAwesome1.IconSize = value; }
        public Color IconColor { get => greenIconAwesome1.IconColor; set => greenIconAwesome1.IconColor = value; }
        public string CharSet { get => greenIconAwesome1.CharSet; set => greenIconAwesome1.CharSet = value; }
        public Padding PaddingIcon { get => greenIconAwesome1.PaddingIcon; set => greenIconAwesome1.PaddingIcon = value; }
       

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            greenShapes1.Rectangle = new Rectangle(2, 2, DisplayRectangle.Width - 4, DisplayRectangle.Height - 4);

            greenShapes2.Rectangle = new Rectangle(2, DisplayRectangle.Bottom - 42, DisplayRectangle.Width-4, 40);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
           
            this.Region = new Region(ShapePath(new Rectangle(1, 1, Width - 2, Height - 2), Radius));
        }

        public GraphicsPath ShapePath(RectangleF r, int curve)
        {
            GraphicsPath g;
            curve = (curve >= (int)r.Height) ? (int)r.Height : curve;
            g = new GraphicsPath(FillMode.Winding);

            g.AddArc(r.X, r.Y, curve, curve, 180f, 90f);
            g.AddArc(r.Right - curve, r.Y, curve, curve, 270f, 90f);
            g.AddArc(r.Right - curve, r.Bottom - curve, curve, curve, 0f, 90f);
            g.AddArc(r.X, r.Bottom - curve, curve, curve, 90f, 90f);

            g.CloseFigure();
            return g;

        }

        private void userWidget_Load(object sender, EventArgs e)
        {

        }
    }
}
