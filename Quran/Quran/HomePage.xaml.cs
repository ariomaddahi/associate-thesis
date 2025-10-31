using Quran.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Quran
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class HomePage : Page
    {
        public ObservableCollection<Surah> QuranSurahs { get; set; }

        public HomePage()
        {
            this.InitializeComponent();

            QuranSurahs = new ObservableCollection<Surah>();
        }

        public async void PageLoad()
        {
            try
            {
                if (NetworkInterface.GetIsNetworkAvailable() == false)
                {
                    CheckInternetStackPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    HomePageProgressRing.IsActive = true;
                    HomePageProgressRing.Visibility = Visibility.Visible;

                    await CallToQuranApi.QuranSurahsAsync(QuranSurahs);

                    HomePageProgressRing.IsActive = false;
                    HomePageProgressRing.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception)
            {
                HomePageProgressRing.IsActive = false;
                HomePageProgressRing.Visibility = Visibility.Collapsed;

                CatchStackPanel.Visibility = Visibility.Visible;
                ExceptionTextBlock.Text = "Connection Failed! Please Try Again";
                //ExceptionTextBlock.Text = ex.Message + "\n Please Try Again";
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            PageLoad();
        }

        private void GridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedSurah = (Surah)e.ClickedItem;

            var numberOfSurah = selectedSurah.number;

            SurahFrame.Navigate(typeof(SurahPage), numberOfSurah);

            GridViewGrid.Visibility = Visibility.Collapsed;
        }

        private void CheckInternetRefresh_Click(object sender, RoutedEventArgs e)
        {
            CheckInternetStackPanel.Visibility = Visibility.Collapsed;
            CatchStackPanel.Visibility = Visibility.Collapsed;

            PageLoad();
        }
    }
}