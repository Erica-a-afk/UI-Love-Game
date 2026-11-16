using System;
using System.Linq;
using _01._Scripts.TextBoxScripts.Structs;
using CsvHelper.Configuration;

namespace _01._Scripts.TextBoxScripts
{
    public sealed class TextDataMap : ClassMap<TextData>
    {
        public TextDataMap()
        {
            Map(x => x.characters).Convert(args =>
            {
                string cell = args.Row.GetField("characters") ?? "";

                return cell
                    .Split('|', StringSplitOptions.RemoveEmptyEntries)
                    .Select(value =>
                        (CharacterType)Enum.Parse(
                            typeof(CharacterType),
                            value.Trim(),
                            ignoreCase: true
                        )
                    )
                    .ToArray();
            });
        
            Map(x => x.emotions).Convert(args =>
            {
                string cell = args.Row.GetField("emotions") ?? "";

                return cell
                    .Split('|', StringSplitOptions.RemoveEmptyEntries)
                    .Select(value =>
                        (EmotionType)Enum.Parse(
                            typeof(EmotionType),
                            value.Trim(),
                            ignoreCase: true
                        )
                    )
                    .ToArray();
            });
        
            Map(x => x.curCharacter);
        
            Map(x => x.name);
        
            Map(x => x.text);
        
            Map(x => x.changeScene);

            Map(x => x.isSelect);
            
            Map(x => x.BackgroundImageType);
            
            Map(x => x.selectText).Convert(args =>
            {
                string cell = args.Row.GetField("selectText") ?? "";

                return cell
                    .Split('|', StringSplitOptions.None)
                    .ToArray();
            });
            
            Map(x => x.selectionText).Convert(args =>
            {
                var row = args.Row;

                if (!row.GetField<bool>("isSelect"))
                    return Array.Empty<TextData>();

                string[] Split(string value)
                {
                    if (string.IsNullOrWhiteSpace(value))
                        return Array.Empty<string>();

                    return value.Split('|')
                        .Select(x => x.Trim())
                        .ToArray();
                }

                // 앞쪽 TextData의 정보를 읽음.
                var original = new TextData
                {
                    characters = Split(row.GetField("characters"))
                        .Select(x => (CharacterType)Enum.Parse(
                            typeof(CharacterType), x, true))
                        .ToArray(),

                    emotions = Split(row.GetField("emotions"))
                        .Select(x => (EmotionType)Enum.Parse(
                            typeof(EmotionType), x, true))
                        .ToArray(),

                    curCharacter = row.GetField<CharacterType>("curCharacter"),
                    name = row.GetField("name"),
                    changeScene = row.GetField<bool>("changeScene"),

                    BackgroundImageType =
                        row.GetField<BackgroundImageType>("BackgroundImageType"),

                    selectText = Split(row.GetField("selectText")),

                    // 자식 대사에서 선택지가 다시 뜨는 것을 방지.
                    isSelect = false,
                    selectionText = Array.Empty<TextData>()
                };

                var selections = new TextData[3];

                for (int i = 0; i < selections.Length; i++)
                {
                    TextData child = original;
                    child.text = row.GetField("selectionText", i);

                    selections[i] = child;
                }

                return selections;
            });

            Map(x => x.isEnd).Convert(args =>
            {
                string cell = args.Row.GetField("isEnd");

                return string.Equals(
                    cell?.Trim(),
                    "TRUE",
                    StringComparison.OrdinalIgnoreCase);
            });
        }
    }
}