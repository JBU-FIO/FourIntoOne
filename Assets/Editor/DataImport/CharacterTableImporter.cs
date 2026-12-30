using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using FourIntoOne.Data;

namespace FourIntoOne.EditorTools.DataImport
{
    /// <summary>
    /// Assets/Data/Tables/Character.csv를 Assets/Data/Generated/Character의
    /// CharacterTableData 에셋으로 변환한다. CSV가 바뀌면 자동으로, 메뉴로는 수동으로 실행된다.
    /// </summary>
    public class CharacterTableImporter : AssetPostprocessor
    {
        private const string TablesFolder = "Assets/Data/Tables";
        private const string GeneratedFolder = "Assets/Data/Generated/Character";
        private const string CharacterCsvPath = TablesFolder + "/Character.csv";

        private static readonly string[] RequiredColumns =
        {
            "id", "nameKey", "maxHp", "maxMp", "attack", "defense", "speed"
        };

        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (importedAssets.Any(path => path == CharacterCsvPath))
                ImportCharacterTable();
        }

        [MenuItem("Tools/Data/Reimport All")]
        public static void ReimportAll()
        {
            ImportCharacterTable();
        }

        private static void ImportCharacterTable()
        {
            if (!File.Exists(CharacterCsvPath))
            {
                Debug.LogWarning($"[CharacterTableImporter] {CharacterCsvPath} 파일이 없습니다.");
                return;
            }

            string text = File.ReadAllText(CharacterCsvPath, Encoding.UTF8);
            var rows = ParseCsv(text).Where(r => r.Length > 1 || !string.IsNullOrEmpty(r[0])).ToList();

            if (rows.Count == 0)
            {
                Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath}: 데이터가 비어 있습니다.");
                return;
            }

            var header = rows[0];
            var columnIndex = new Dictionary<string, int>();
            for (int c = 0; c < header.Length; c++) columnIndex[header[c].Trim()] = c;

            var missingColumns = RequiredColumns.Where(col => !columnIndex.ContainsKey(col)).ToList();
            if (missingColumns.Count > 0)
            {
                Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath}: 필수 열 누락 - {string.Join(", ", missingColumns)}");
                return;
            }

            var parsedRows = new List<CharacterRow>();
            var seenIds = new HashSet<string>();
            bool hasError = false;

            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                int rowNumber = r + 1; // 1-based, 헤더 포함

                string Get(string col)
                {
                    int idx = columnIndex[col];
                    return idx < row.Length ? row[idx] : string.Empty;
                }

                string id = Get("id").Trim();
                string nameKey = Get("nameKey").Trim();

                if (string.IsNullOrEmpty(id))
                {
                    Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath} {rowNumber}행: id가 비어 있습니다.");
                    hasError = true;
                    continue;
                }

                if (string.IsNullOrEmpty(nameKey))
                {
                    Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath} {rowNumber}행({id}): nameKey가 비어 있습니다.");
                    hasError = true;
                    continue;
                }

                if (!seenIds.Add(id))
                {
                    Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath} {rowNumber}행: id '{id}'가 중복됩니다.");
                    hasError = true;
                    continue;
                }

                int maxHp = 0, maxMp = 0, attack = 0, defense = 0, speed = 0;

                bool numbersOk =
                    TryParseNonNegativeInt(Get("maxHp"), out maxHp) &&
                    TryParseNonNegativeInt(Get("maxMp"), out maxMp) &&
                    TryParseNonNegativeInt(Get("attack"), out attack) &&
                    TryParseNonNegativeInt(Get("defense"), out defense) &&
                    TryParseNonNegativeInt(Get("speed"), out speed);

                if (!numbersOk)
                {
                    Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath} {rowNumber}행({id}): 숫자 열 형식 오류 또는 음수 값이 있습니다.");
                    hasError = true;
                    continue;
                }

                parsedRows.Add(new CharacterRow(id, nameKey, maxHp, maxMp, attack, defense, speed));
            }

            if (hasError)
            {
                Debug.LogError($"[CharacterTableImporter] {CharacterCsvPath}: 오류가 있어 이번 임포트를 건너뜁니다. 기존 값을 유지합니다.");
                return;
            }

            EnsureFolder("Assets/Data", "Generated");
            EnsureFolder("Assets/Data/Generated", "Character");

            var existingAssets = AssetDatabase.FindAssets("t:CharacterTableData", new[] { GeneratedFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<CharacterTableData>)
                .ToDictionary(a => a.Id, a => a);

            foreach (var row in parsedRows)
            {
                CharacterTableData asset;

                if (existingAssets.TryGetValue(row.Id, out asset))
                {
                    // 기존 에셋을 그대로 갱신해 씬/프리팹의 참조(GUID)를 유지한다.
                }
                else
                {
                    asset = ScriptableObject.CreateInstance<CharacterTableData>();
                    AssetDatabase.CreateAsset(asset, $"{GeneratedFolder}/{row.Id}.asset");
                }

                asset.ApplyRow(row.Id, row.NameKey, row.MaxHp, row.MaxMp, row.Attack, row.Defense, row.Speed);
                EditorUtility.SetDirty(asset);
            }

            var tableIds = new HashSet<string>(parsedRows.Select(r => r.Id));
            foreach (var removedId in existingAssets.Keys.Where(id => !tableIds.Contains(id)))
            {
                Debug.LogWarning($"[CharacterTableImporter] 테이블에서 사라진 id '{removedId}'의 에셋이 {GeneratedFolder}에 남아 있습니다. 삭제 여부를 직접 확인해주세요.");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[CharacterTableImporter] {CharacterCsvPath} 임포트 완료: {parsedRows.Count}행 처리.");
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
                AssetDatabase.CreateFolder(parent, name);
        }

        private static bool TryParseNonNegativeInt(string raw, out int value)
        {
            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 0)
                return true;

            value = 0;
            return false;
        }

        private readonly struct CharacterRow
        {
            public readonly string Id;
            public readonly string NameKey;
            public readonly int MaxHp;
            public readonly int MaxMp;
            public readonly int Attack;
            public readonly int Defense;
            public readonly int Speed;

            public CharacterRow(string id, string nameKey, int maxHp, int maxMp, int attack, int defense, int speed)
            {
                Id = id;
                NameKey = nameKey;
                MaxHp = maxHp;
                MaxMp = maxMp;
                Attack = attack;
                Defense = defense;
                Speed = speed;
            }
        }

        /// <summary>
        /// 따옴표로 감싼 필드 안의 쉼표/줄바꿈/이스케이프된 따옴표("")를 처리하는 최소 CSV 파서.
        /// </summary>
        private static List<string[]> ParseCsv(string text)
        {
            var rows = new List<string[]>();
            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            int i = 0;
            int length = text.Length;

            while (i < length)
            {
                char c = text[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i += 2;
                            continue;
                        }

                        inQuotes = false;
                        i++;
                        continue;
                    }

                    field.Append(c);
                    i++;
                    continue;
                }

                switch (c)
                {
                    case '"':
                        inQuotes = true;
                        i++;
                        break;
                    case ',':
                        fields.Add(field.ToString());
                        field.Clear();
                        i++;
                        break;
                    case '\r':
                        i++;
                        break;
                    case '\n':
                        fields.Add(field.ToString());
                        field.Clear();
                        rows.Add(fields.ToArray());
                        fields = new List<string>();
                        i++;
                        break;
                    default:
                        field.Append(c);
                        i++;
                        break;
                }
            }

            if (field.Length > 0 || fields.Count > 0)
            {
                fields.Add(field.ToString());
                rows.Add(fields.ToArray());
            }

            return rows;
        }
    }
}
