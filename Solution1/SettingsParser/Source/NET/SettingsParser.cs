using System;
using System.Collections;
using System.Data;
using System.Text.RegularExpressions;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssSettingsParser {

	public class CssSettingsParser: IssSettingsParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssSettingsText"></param>
		/// <param name="ssSettings"></param>
		public void MssSettings_Read(string ssSettingsText, out RLSettingRecordList ssSettings) {

            // Create a new Setting list to return in the output
            ssSettings = new RLSettingRecordList();
            // Create a Regular Expression to match the <Key>=<Value> pairs
            Regex rx = new Regex(@"\s*(\w+)[ \t]*=[ \t]*([^\n\r]+)");
            // Find the matches on the settings text
            MatchCollection matches = rx.Matches(ssSettingsText);
            // Report on each match.
            foreach (Match match in matches)
            {
                // Create a new Setting structure
                var setting = new RCSettingRecord();
                // Fill Setting with matched information
                setting.ssSTSetting.ssKey = match.Groups[1].Value;
                setting.ssSTSetting.ssValue = match.Groups[2].Value;
                // Append the new Setting to output list
                ssSettings.Append(setting);
            }


        } // MssSettings_Read


    } // CssSettingsParser

} // OutSystems.NssSettingsParser

