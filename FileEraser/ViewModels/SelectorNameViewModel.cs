using FileEraser.Models;
using Livet;
using Reactive.Bindings;

namespace FileEraser.ViewModels
{
	public class SelectorNameViewModel : ViewModel, ISelectorViewModel
	{
		public ReactivePropertySlim<string> TextBox1 { get; } = new();

		public SelectorNameViewModel(FileSelectorName fileSelector)
		{
			TextBox1.Value = fileSelector?.Pattern;
		}

		public IFileSelector GetFileSelector()
		{
			if (!string.IsNullOrEmpty(TextBox1.Value)) {
				return new FileSelectorName(TextBox1.Value);
			} else {
				return null;
			}
		}
	}
}
