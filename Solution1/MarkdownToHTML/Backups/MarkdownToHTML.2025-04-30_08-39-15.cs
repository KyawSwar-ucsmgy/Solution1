using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssMarkdownToHTML {

	public class CssMarkdownToHTML: IssMarkdownToHTML {

		/// <summary>
		/// This action is created for to convert the markdown text to HTML format
		/// </summary>
		/// <param name="ssMarkdown"></param>
		/// <param name="ssHTML"></param>
		public void MssMarkdown_ConvertToHTML(string ssMarkdown, out string ssHTML) {
			ssHTML = CommonMark.CommonMarkConverter.Convert(ssMarkdown);
			// TODO: Write implementation for action
		} // MssMarkdown_ConvertToHTML

	} // CssMarkdownToHTML

} // OutSystems.NssMarkdownToHTML

