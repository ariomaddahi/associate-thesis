using Quran.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace Quran
{
    class CallToQuranApi
    {
        private static async Task<SurahList> Call()
        {
            string url = String.Format("http://api.alquran.cloud/v1/surah");

            // Call out to Quran
            HttpClient http = new HttpClient();
            var response = await http.GetAsync(url);
            var jsonMessage = await response.Content.ReadAsStringAsync();

            // Response -> string / json -> deserialize
            var serializer = new DataContractJsonSerializer(typeof(SurahList));
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(jsonMessage));

            var result = (SurahList)serializer.ReadObject(ms);
            return result;
        }

        private static async Task<RootObject> Call(int numberOfSurah, string version)
        {
            string Url = "";
            switch (version)
            {
                case "":
                    Url = String.Format("http://api.alquran.cloud/v1/surah/{0}", numberOfSurah);
                    break;
                case "fa.makarem":
                    Url = String.Format("http://api.alquran.cloud/v1/surah/{0}/{1}", numberOfSurah, version);
                    break;
                case "en.asad":
                    Url = String.Format("http://api.alquran.cloud/v1/surah/{0}/{1}", numberOfSurah, version);
                    break;
            }

            // Call out to Quran
            HttpClient http = new HttpClient();
            var response = await http.GetAsync(Url);
            var jsonMessage = await response.Content.ReadAsStringAsync();

            // Response -> string / json -> deserialize
            var serializer = new DataContractJsonSerializer(typeof(RootObject));
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(jsonMessage));

            var result = (RootObject)serializer.ReadObject(ms);
            return result;
        }

        private static async Task Fetch(ObservableCollection<Surah> quranSurahs)
        {
            var surahsList = await Call();

            var surahs = surahsList.data;

            foreach (var surah in surahs)
            {
                quranSurahs.Add(surah);
            }
        }

        private static async Task Fetch(ObservableCollection<Ayah> surahAyahs, int numberOfSurah, string version)
        {
            var ayahsList = await Call(numberOfSurah, version);

            var ayahs = ayahsList.data;

            foreach (var ayah in ayahs.ayahs)
            {
                surahAyahs.Add(ayah);
            }
        }


        // Get Surah List
        private static async Task<SurahList> GetQuranSurahsAsync()
        {
            var x = await Call();
            return x;
        }

        public static async Task QuranSurahsAsync(ObservableCollection<Surah> quranSurahs)
        {
            await Fetch(quranSurahs);
        }


        // Get Surah Ayahs
        private static async Task<RootObject> GetSurahAyahsAsync(int numberOfSurah)
        {
            var x = await Call(numberOfSurah, "");
            return x;
        }

        public static async Task SurahAyahsAsync(ObservableCollection<Ayah> surahAyahs, int numberOfSurah)
        {
            await Fetch(surahAyahs, numberOfSurah, "");
        }


        // Get Surah Ayahs Persian
        private static async Task<RootObject> GetSurahAyahsPersianAsync(int numberOfSurah)
        {
            var x = await Call(numberOfSurah, "fa.makarem");
            return x;
        }

        public static async Task SurahAyahsPersianAsync(ObservableCollection<Ayah> surahAyahsPersian, int numberOfSurah)
        {
            await Fetch(surahAyahsPersian, numberOfSurah, "fa.makarem");
        }


        // Get Surah Ayahs English
        private static async Task<RootObject> GetSurahAyahsEnglishAsync(int numberOfSurah)
        {
            var x = await Call(numberOfSurah, "en.asad");
            return x;
        }

        public static async Task SurahAyahsEnglishAsync(ObservableCollection<Ayah> surahAyahsEnglish, int numberOfSurah)
        {
            await Fetch(surahAyahsEnglish, numberOfSurah, "en.asad");
        }


        // Play Surah Audio
        public static MediaPlayer mediaPlayer = new MediaPlayer();

        public static void PlaySurahAudio(int numberOfSurah)
        {
            string url = String.Format("http://cdn.alquran.cloud/media/audio/ayah/ar.abdulbasitmurattal/{0}", numberOfSurah);
            System.Uri manifestUri = new Uri(url);
            mediaPlayer.Source = MediaSource.CreateFromUri(manifestUri);

            if(mediaPlayer.PlaybackSession.PlaybackState == MediaPlaybackState.Playing)
            {
                mediaPlayer.PlaybackSession.Position = TimeSpan.Zero;
            }
            
            mediaPlayer.Play();
        }
    }
}