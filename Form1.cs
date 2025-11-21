using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ECE2310_HW5_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n;
            double Val_e = 1;
            listBox1.Items.Clear();              //clear items from listbox
            n = Convert.ToInt32(textBox1.Text);  //read the string from the
                                                 //textbox and converts to int
            int fac = 1;                         //set the factorial value
            for(int i = 1; i < n; i++)           //loop to execute factorial
            {                
                fac *= i;                        //factorial equation
                listBox1.Items.Add(i.ToString() + "!= " + fac.ToString());

                //value of e
                Val_e += 1.0 / fac;                //equation for e
                Val_e = Math.Round(Val_e,6);       //rounding to the 6th
                                                   //decimal place
                textBox2.Text = Val_e.ToString();  //display the value of e
                                                   //in the texbox
            }
            
        }
    }
}
