using System;
using System.Windows.Forms;
using Calin.WinForms.Extensions.Binding;

namespace EmptyWinForms
{
    public partial class Form1 : Form
    {
        private readonly TestModel _model = new TestModel();

        public Form1()
        {
            InitializeComponent();

            numTest.BindConverted(
                c => c.Value,
                _model,
                vm => vm.Test,
                model => Convert.ToDecimal(model),
                view => Convert.ToDouble(view));

            tbTest.BindNumber(c => c.Text, _model, vm => vm.Test, "F3");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
