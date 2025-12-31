using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssCSVParser {

	public class CssCSVParser: IssCSVParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssCsvText_"></param>
		/// <param name="ssParsedPersons_"></param>
		public void MssParseCSV(string ssCsvText_, out RLPersonRecordList ssParsedPersons_) {
			ssParsedPersons_ = new RLPersonRecordList();

			var lines = ssCsvText_.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            //foreach (var line in lines)
            //{
            //	var parts = line.Split(',');

            //	if (parts.Length >= 3)
            //	{
            //		var record = new RCPersonRecord();
            //		record.ssSTPerson.ssName = parts[0].Trim();
            //		record.ssSTPerson.ssEmail = parts[1].Trim();
            //		record.ssSTPerson.ssAge = int.TryParse(parts[2].Trim(), out int age) ? age : 0;

            //		ssParsedPersons_.Add(record);
            //	}
            //}

            // Skip the header by starting from index 1
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                string[] values = line.Split(',');

                if (values.Length >= 3)
                {
                    var record = new RCPersonRecord();
                    record.ssSTPerson.ssName = values[0].Trim();
                    record.ssSTPerson.ssEmail = values[1].Trim();

                    int age;
                    if (int.TryParse(values[2].Trim(), out age))
                        record.ssSTPerson.ssAge = age;
                    else
                        record.ssSTPerson.ssAge = 0;

                    ssParsedPersons_.Append(record);
                }
            }

            // TODO: Write implementation for action
        } // MssParseCSV


    } // CssCSVParser

} // OutSystems.NssCSVParser

