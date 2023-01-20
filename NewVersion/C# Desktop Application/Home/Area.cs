using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Diagnostics;
using Newtonsoft.Json;
using Home.Repositories;

namespace Home
{
    public class Area
    {
        [JsonIgnore]
        public Label areaLabel { get; set; }
        [JsonIgnore]
        public Label labelCurrentValue { get; set; }
        [JsonIgnore]
        public Label Overloadlabel { get; set; }
        public int areaCount { get; set; }

        //public string Name { get; set; }
        public int xMin { get; set; }
        public int xMax { get; set; }
        public int yMin { get; set; }
        public int yMax { get; set; }

        [JsonIgnore]
        public List<Point> points = new List<Point>();
        [JsonIgnore]
        public bool labelClicked { get; set; }
      //  public Image image { get;set; }

        public Area()

        {
            areaLabel = new Label();
        }

        public void initArea()
        {
            //areaLabel.Click += Label_Click;
            // this.label.DoubleClick += Label_DoubleClick;

        }
        //public void initlabel()
        // {
        //}

        /* private void Label_DoubleClick(object sender, EventArgs e)
         {

             Editlabel editform = new Editlabel(this);

             editform.ShowDialog();
         }*/

        private void Label_Click(object sender, EventArgs e)
        {
            labelClicked = true;
            // Debug.WriteLine(labelClicked);
            //Debug.WriteLine(this.ToString());
        }

        public void calculateBoundries(int maxWidth, int maxHeight)
        {
            //int x1 = 0, x0 = maxWidth;
            //int y1 = 0, y0 = maxHeight;
            //this.areas = areas;
            xMin = maxWidth;
            yMin = maxHeight;
            xMax = 0;
            yMax = 0;

            points.ForEach(point =>
            {
                // Debug.WriteLine("Y "+point.Y);
                if (point.X > xMax)
                {
                    xMax = point.X;
                }
                else if (point.X < xMin)
                {
                    xMin = point.X;
                }
                if (point.Y > yMax)
                {
                    yMax = point.Y;
                }
                else if (point.Y < yMin)
                {
                    yMin = point.Y;
                }
            });

            //xMin += 142;
            //yMin -= 95;
        }

        //public override string ToString()
        //{
        //  return "Xmin = " + xMin + " Ymin = " + yMin + " Xmax = " + xMax + " Ymax = " + yMax;
        //}
    }



}
