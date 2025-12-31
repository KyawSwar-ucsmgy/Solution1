using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssMarkdownToHTML {

	public interface IssMarkdownToHTML {

		/// <summary>
		/// This action is created for to convert the markdown text to HTML format
		/// </summary>
		/// <param name="ssMarkdown"></param>
		/// <param name="ssHTML"></param>
		void MssMarkdown_ConvertToHTML(string ssMarkdown, out string ssHTML);

	} // IssMarkdownToHTML

} // OutSystems.NssMarkdownToHTML
