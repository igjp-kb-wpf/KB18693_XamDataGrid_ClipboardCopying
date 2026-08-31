using Infragistics.Windows.DataPresenter;
using Infragistics.Windows.Editors;
using KB18693_WpfApp1.Model;
using System.Windows;

namespace KB18693_WpfApp1;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void XamDataGrid_ClipboardCopying(object sender, Infragistics.Windows.DataPresenter.Events.ClipboardCopyingEventArgs e)
    {
        foreach (var cellValueHolder in e.Values)
        {
            if (cellValueHolder.Value is decimal price)
            {
                cellValueHolder.Value = price.ToString("N0");
                cellValueHolder.IsDisplayText = true;
            }
        }
    }
}