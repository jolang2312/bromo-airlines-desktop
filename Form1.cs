using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BromoAirlines1
{
    public partial class Form1 : Form
    {
        private BromoAirlinesEntities
            db = new BromoAirlinesEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void Form1_load(object sender, EventArgs e)
        {
            var bandaras = db.Bandaras.ToList();
            var collection = new AutoCompleteStringCollection();
            textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;

            textBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox2.AutoCompleteSource = AutoCompleteSource.CustomSource;
            foreach (var bandar in bandaras)
            {
                collection.Add(bandar.Nama);
            }

            textBox1.AutoCompleteCustomSource = collection;
            textBox2.AutoCompleteCustomSource = collection;
        }
    }
}
