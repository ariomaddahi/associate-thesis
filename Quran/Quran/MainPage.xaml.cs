using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace Quran
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void MyNav_Loaded(object sender, RoutedEventArgs e)
        {
            foreach (NavigationViewItemBase item in NavView.MenuItems)
            {
                if (item is NavigationViewItem && item.Tag.ToString() == "HomePage")
                {
                    NavView.SelectedItem = item;
                    break;
                }
            }
        }

        private void MyNav_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            switch (args.InvokedItem)
            {
                case "Home":
                    ContentFrame.Navigate(typeof(HomePage));
                    NavView.Header = "Home";
                    break;

                case "Help":
                    ContentFrame.Navigate(typeof(HelpPage));
                    NavView.Header = "Help";
                    break;
            }
        }

        private void MyNav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            NavigationViewItem item = args.SelectedItem as NavigationViewItem;

            switch (item.Tag)
            {
                case "HomePage":
                    ContentFrame.Navigate(typeof(HomePage));
                    NavView.Header = "Home";
                    break;

                case "HelpPage":
                    ContentFrame.Navigate(typeof(HelpPage));
                    NavView.Header = "Help";
                    break;
            }
        }

        //Show NavigationView FooterPane About Flyout
        private void NavigationViewItem_Tapped(object sender, TappedRoutedEventArgs e)
        {
            FlyoutBase.ShowAttachedFlyout((FrameworkElement)sender);
        }

        public void ShowChapters()
        {
            ContentFrame.Navigate(typeof(HomePage));

            NavigateSelectedItem();
        }

        public void GoToHelp()
        {
            ContentFrame.Navigate(typeof(HelpPage));

            NavigateSelectedItem();
        }

        private void NavigateSelectedItem()
        {
            //get the Type of the currently displayed page
            var pageName = this.ContentFrame.Content.GetType().Name;
            //find menu item that has the matching tag
            var menuItem = NavView.MenuItems
                                     .OfType<NavigationViewItem>()
                                     .Where(item => item.Tag.ToString() == pageName)
                                     .First();
            //select
            NavView.SelectedItem = menuItem;
        }
    }
}
