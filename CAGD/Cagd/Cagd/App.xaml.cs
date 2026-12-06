using System.Configuration;
using System.Data;
using System.Windows;
using CommunityToolkit.Mvvm.Messaging;

namespace Cagd;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    
    public new static App Current => (App)Application.Current;
    
    public IMessenger Messenger { get; } = WeakReferenceMessenger.Default;
}