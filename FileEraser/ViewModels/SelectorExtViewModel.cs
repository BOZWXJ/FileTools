using FileEraser.Models;
using Livet;
using Reactive.Bindings;

namespace FileEraser.ViewModels
{
	public class SelectorExtViewModel : ViewModel, ISelectorViewModel
	{
		public ReactivePropertySlim<string> TextBox1 { get; } = new();

		public SelectorExtViewModel(FileSelectorExt  selector)
		{
			TextBox1.Value = selector?.Extension;
		}

		public IFileSelector GetFileSelector()
		{
			if (!string.IsNullOrEmpty(TextBox1.Value)) {
				return new FileSelectorExt(TextBox1.Value);
			} else {
				return null;
			}
		}
	}
}
