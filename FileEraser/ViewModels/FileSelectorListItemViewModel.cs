using FileEraser.Models;
using Livet;
using Reactive.Bindings;
using Reactive.Bindings.Extensions;

namespace FileEraser.ViewModels
{
	public class FileSelectorListItemViewModel(IFileSelector item) : ViewModel
	{
		public ReadOnlyReactivePropertySlim<string> Description { get; } = item.ObserveProperty(p => p.Description).ToReadOnlyReactivePropertySlim();

		public IFileSelector Selector { get; } = item;
	}
}
