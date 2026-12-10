using FileEraser.Models;
using Livet;
using Reactive.Bindings;

namespace FileEraser.ViewModels
{
	public class SelectorDateViewModel(FileSelectorDate selector) : ViewModel, ISelectorViewModel
	{
		public ReactivePropertySlim<int> Days { get; } = new();
		public ReactivePropertySlim<string> Comparison { get; } = new();

		public IFileSelector GetFileSelector()
		{
			return new FileSelectorDate();
		}
	}
}
