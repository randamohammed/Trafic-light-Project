using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trafic_light_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          ctlrtraficlightProject1.Start();
          ctlrtraficlightProject2.Start();
        }

      

        private void ctlrtraficlightProject1_OrangeLightOn(object sender, ctlrtraficlightProject.TraficLightEventArgs e)
        {
           
               
            
           
        }

        private void ctlrtraficlightProject2_OrangeLightOn(object sender, ctlrtraficlightProject.TraficLightEventArgs e)
        {
          
        }
    }
}
