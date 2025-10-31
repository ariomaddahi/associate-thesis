using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quran.Models
{
    // Surah List

    public class Surah
    {
        public int number { get; set; }
        public string name { get; set; }
        public string englishName { get; set; }
        public string englishNameTranslation { get; set; }
        public int numberOfAyahs { get; set; }
        public string revelationType { get; set; }
    }

    public class SurahList
    {
        public int code { get; set; }
        public string status { get; set; }
        public List<Surah> data { get; set; }
    }

    // Surah Ayahs

    public class Ayah
    {
        public int number { get; set; }
        public string text { get; set; }
        public string audio { get; set; }
        public int numberInSurah { get; set; }
        public int juz { get; set; }
        public int manzil { get; set; }
        public int page { get; set; }
        public int ruku { get; set; }
        public int hizbQuarter { get; set; }
        public bool sajda { get; set; }
    }

    public class Edition
    {
        public string identifier { get; set; }
        public string language { get; set; }
        public string name { get; set; }
        public string englishName { get; set; }
        public string format { get; set; }
        public string type { get; set; }
    }

    public class Data
    {
        public int number { get; set; }
        public string name { get; set; }
        public string englishName { get; set; }
        public string englishNameTranslation { get; set; }
        public string revelationType { get; set; }
        public int numberOfAyahs { get; set; }
        public List<Ayah> ayahs { get; set; }
        public Edition edition { get; set; }
    }

    public class RootObject
    {
        public int code { get; set; }
        public string status { get; set; }
        public Data data { get; set; }
        //public List<Data> dataAudio { get; set; }
    }
}
