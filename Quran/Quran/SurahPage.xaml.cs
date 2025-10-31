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
    public sealed partial class SurahPage : Page
    {
        bool enLoad = false;
        bool faLoad = false;
        int numberOfSurah;

        public ObservableCollection<Ayah> SurahAyahs { get; set; }
        public ObservableCollection<Ayah> SurahAyahsEnglish { get; set; }
        public ObservableCollection<Ayah> SurahAyahsPersian { get; set; }

        public SurahPage()
        {
            this.InitializeComponent();

            SurahAyahs = new ObservableCollection<Ayah>();
            SurahAyahsEnglish = new ObservableCollection<Ayah>();
            SurahAyahsPersian = new ObservableCollection<Ayah>();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (NetworkInterface.GetIsNetworkAvailable() == false)
                {
                    CheckInternetStackPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    SurahPageProgressRing.IsActive = true;
                    SurahPageProgressRing.Visibility = Visibility.Visible;

                    await CallToQuranApi.SurahAyahsAsync(SurahAyahs, numberOfSurah);

                    SurahPageProgressRing.IsActive = false;
                    SurahPageProgressRing.Visibility = Visibility.Collapsed;

                    MoreButton.Visibility = Visibility.Visible;
                }
            }
            catch (Exception)
            {
                SurahPageProgressRing.IsActive = false;
                SurahPageProgressRing.Visibility = Visibility.Collapsed;

                CatchStackPanel.Visibility = Visibility.Visible;
                ExceptionTextBlock.Text = "Connection Failed! Please Try Again";
                //ExceptionTextBlock.Text = ex.Message + "\nPlease Try Again";
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            numberOfSurah = (int)e.Parameter;
        }

        private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedAyah = (Ayah)e.ClickedItem;

            var numberOfSurah = selectedAyah.number;

            CallToQuranApi.PlaySurahAudio(numberOfSurah);
        }

        private void QuranButton_Click(object sender, RoutedEventArgs e)
        {
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            SurahGrid.Visibility = Visibility.Visible;

            MoreButtonEnTranslateGrid.Visibility = Visibility.Collapsed;
            MoreButtonFaTranslateGrid.Visibility = Visibility.Collapsed;
        }

        private async void EnButton_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Visible;

            if (enLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingEnTranslateGrid.IsActive = true;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsEnglishAsync(SurahAyahsEnglish, numberOfSurah);

                        SurahPageProgressRingEnTranslateGrid.IsActive = false;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;

                        enLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingEnTranslateGrid.IsActive = false;
                    SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockEnTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockEnTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private async void FaButton_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Visible;

            if (faLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingFaTranslateGrid.IsActive = true;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsPersianAsync(SurahAyahsPersian, numberOfSurah);

                        SurahPageProgressRingFaTranslateGrid.IsActive = false;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;

                        faLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingFaTranslateGrid.IsActive = false;
                    SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockFaTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockFaTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private void QuranButtonEnTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            SurahGrid.Visibility = Visibility.Visible;

            MoreButtonEnTranslateGrid.Visibility = Visibility.Collapsed;
            MoreButtonFaTranslateGrid.Visibility = Visibility.Collapsed;
        }

        private async void EnButtonEnTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Visible;

            if (enLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingEnTranslateGrid.IsActive = true;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsEnglishAsync(SurahAyahsEnglish, numberOfSurah);

                        SurahPageProgressRingEnTranslateGrid.IsActive = false;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;

                        enLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingEnTranslateGrid.IsActive = false;
                    SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockEnTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockEnTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private async void FaButtonEnTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Visible;

            if (faLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingFaTranslateGrid.IsActive = true;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsPersianAsync(SurahAyahsPersian, numberOfSurah);

                        SurahPageProgressRingFaTranslateGrid.IsActive = false;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;

                        faLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingFaTranslateGrid.IsActive = false;
                    SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockFaTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockFaTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private void QuranButtonFaTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            SurahGrid.Visibility = Visibility.Visible;

            MoreButtonFaTranslateGrid.Visibility = Visibility.Collapsed;
            MoreButtonEnTranslateGrid.Visibility = Visibility.Collapsed;
        }

        private async void EnButtonFaTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Visible;

            if (enLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingEnTranslateGrid.IsActive = true;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsEnglishAsync(SurahAyahsEnglish, numberOfSurah);

                        SurahPageProgressRingEnTranslateGrid.IsActive = false;
                        SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;

                        enLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingEnTranslateGrid.IsActive = false;
                    SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockEnTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockEnTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private async void FaButtonFaTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            SurahGrid.Visibility = Visibility.Collapsed;
            EnTranslateGrid.Visibility = Visibility.Collapsed;
            FaTranslateGrid.Visibility = Visibility.Visible;

            if (faLoad == false)
            {
                try
                {
                    if (NetworkInterface.GetIsNetworkAvailable() == false)
                    {
                        CheckInternetStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        SurahGrid.Visibility = Visibility.Collapsed;
                        EnTranslateGrid.Visibility = Visibility.Collapsed;
                        FaTranslateGrid.Visibility = Visibility.Visible;

                        SurahPageProgressRingFaTranslateGrid.IsActive = true;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Visible;

                        await CallToQuranApi.SurahAyahsPersianAsync(SurahAyahsPersian, numberOfSurah);

                        SurahPageProgressRingFaTranslateGrid.IsActive = false;
                        SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                        MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;

                        faLoad = true;
                    }
                }
                catch (Exception)
                {
                    SurahPageProgressRingFaTranslateGrid.IsActive = false;
                    SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                    CatchStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                    ExceptionTextBlockFaTranslateGrid.Text = "Connection Failed! Please Try Again";
                    //ExceptionTextBlockFaTranslateGrid.Text = ex.Message + "\nPlease Try Again";
                }
            }
            else
            {
                SurahGrid.Visibility = Visibility.Collapsed;
                EnTranslateGrid.Visibility = Visibility.Collapsed;
                FaTranslateGrid.Visibility = Visibility.Visible;
                MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;
            }
        }

        private async void CheckInternetRefreshButton_Click(object sender, RoutedEventArgs e)
        {
            CheckInternetStackPanel.Visibility = Visibility.Collapsed;
            CatchStackPanel.Visibility = Visibility.Collapsed;

            try
            {
                if (NetworkInterface.GetIsNetworkAvailable() == false)
                {
                    CheckInternetStackPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    SurahPageProgressRing.IsActive = true;
                    SurahPageProgressRing.Visibility = Visibility.Visible;

                    await CallToQuranApi.SurahAyahsAsync(SurahAyahs, numberOfSurah);

                    SurahPageProgressRing.IsActive = false;
                    SurahPageProgressRing.Visibility = Visibility.Collapsed;

                    MoreButton.Visibility = Visibility.Visible;
                }
            }
            catch (Exception)
            {
                SurahPageProgressRing.IsActive = false;
                SurahPageProgressRing.Visibility = Visibility.Collapsed;

                CatchStackPanel.Visibility = Visibility.Visible;
                ExceptionTextBlock.Text = "Connection Failed! Please Try Again";
                //ExceptionTextBlock.Text = ex.Message + "\nPlease Try Again";
            }
        }

        private async void CheckInternetRefreshButtonEnTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            CheckInternetStackPanelEnTranslateGrid.Visibility = Visibility.Collapsed;
            CatchStackPanelEnTranslateGrid.Visibility = Visibility.Collapsed;

            try
            {
                if (NetworkInterface.GetIsNetworkAvailable() == false)
                {
                    CheckInternetStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                }
                else
                {
                    SurahGrid.Visibility = Visibility.Collapsed;
                    FaTranslateGrid.Visibility = Visibility.Collapsed;
                    EnTranslateGrid.Visibility = Visibility.Visible;

                    SurahPageProgressRingEnTranslateGrid.IsActive = true;
                    SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Visible;

                    await CallToQuranApi.SurahAyahsEnglishAsync(SurahAyahsEnglish, numberOfSurah);

                    SurahPageProgressRingEnTranslateGrid.IsActive = false;
                    SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                    MoreButtonEnTranslateGrid.Visibility = Visibility.Visible;

                    enLoad = true;
                }
            }
            catch (Exception)
            {
                SurahPageProgressRingEnTranslateGrid.IsActive = false;
                SurahPageProgressRingEnTranslateGrid.Visibility = Visibility.Collapsed;

                CatchStackPanelEnTranslateGrid.Visibility = Visibility.Visible;
                ExceptionTextBlockEnTranslateGrid.Text = "Connection Failed! Please Try Again";
                //ExceptionTextBlockEnTranslateGrid.Text = ex.Message + "\nPlease Try Again";
            }
        }

        private async void CheckInternetRefreshButtonFaTranslateGrid_Click(object sender, RoutedEventArgs e)
        {
            CheckInternetStackPanelFaTranslateGrid.Visibility = Visibility.Collapsed;
            CatchStackPanelFaTranslateGrid.Visibility = Visibility.Collapsed;

            try
            {
                if (NetworkInterface.GetIsNetworkAvailable() == false)
                {
                    CheckInternetStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                }
                else
                {
                    SurahGrid.Visibility = Visibility.Collapsed;
                    EnTranslateGrid.Visibility = Visibility.Collapsed;
                    FaTranslateGrid.Visibility = Visibility.Visible;

                    SurahPageProgressRingFaTranslateGrid.IsActive = true;
                    SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Visible;

                    await CallToQuranApi.SurahAyahsPersianAsync(SurahAyahsPersian, numberOfSurah);

                    SurahPageProgressRingFaTranslateGrid.IsActive = false;
                    SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                    MoreButtonFaTranslateGrid.Visibility = Visibility.Visible;

                    faLoad = true;
                }
            }
            catch (Exception)
            {
                SurahPageProgressRingFaTranslateGrid.IsActive = false;
                SurahPageProgressRingFaTranslateGrid.Visibility = Visibility.Collapsed;

                CatchStackPanelFaTranslateGrid.Visibility = Visibility.Visible;
                ExceptionTextBlockFaTranslateGrid.Text = "Connection Failed! Please Try Again";
                //ExceptionTextBlockFaTranslateGrid.Text = ex.Message + "\nPlease Try Again";
            }
        }
    }
}
