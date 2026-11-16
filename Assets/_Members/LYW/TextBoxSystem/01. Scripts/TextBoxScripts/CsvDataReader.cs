using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using JetBrains.Annotations;
using UnityEngine;

namespace _01._Scripts.TextBoxScripts
{
    [UsedImplicitly]
    public static class CsvDataReader<T> where T : struct
    {
        public static List<T>
            ReadData(TextAsset dialogueFile,
                ClassMap<T> map = null)
        {
            using var reader = new StringReader(dialogueFile.text);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            if (map != null) csv.Context.RegisterClassMap(map);

            return csv.GetRecords<T>().ToList();
        }
    }
}