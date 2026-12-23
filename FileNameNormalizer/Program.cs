using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var sjis = Encoding.GetEncoding(932, EncoderFallback.ExceptionFallback, DecoderFallback.ReplacementFallback);

StringBuilder sb = new();

var dir = Directory.GetCurrentDirectory();
foreach (var file in Directory.GetFiles(dir).Select(p => Path.GetFileName(p).Normalize(NormalizationForm.FormC))) {
	sb.Clear();
	foreach (char c in file) {
		try {
			sjis.GetBytes([c]);
			sb.Append(c);
		} catch (EncoderFallbackException) {
			// Shift_JIS に変換できない文字（絵文字や一部の異体字・記号など）は削除
		}
	}
	string dst = sb.ToString();
	if (file != dst) {
		System.Diagnostics.Debug.WriteLine($"{file} -> {sb}");
		if (!File.Exists(dst)) {
			File.Move(file, dst);
		}
	}
}
