using CommunityToolkit.Mvvm.ComponentModel;

namespace EmptyWinForms
{
    internal class TestModel : ObservableObject
    {
        /// <summary></summary>
        public double Test
        {
            get { return _test; }
            set { SetProperty(ref _test, value); }
        }
        private double _test = 1.234;
    }
}
