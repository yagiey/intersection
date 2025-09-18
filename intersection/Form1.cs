namespace intersection
{
	public partial class Form1 : Form
	{
		const double width = 1105;
		const double height = 295;

		public Form1()
		{
			InitializeComponent();
		}

		static bool Equal(double x1, double x2)
		{
			const double delta = 1E-8;
			return Math.Abs(x1 - x2) < delta;
		}

		private void btnCalc_Click(object sender, EventArgs e)
		{
			txtResult.Text = string.Empty;

			List<string> errMsgs = [];
			if (!double.TryParse(txtX1.Text, out double x1))
			{
				errMsgs.Add("x1: failed to parse as a number.");
			}
			if (!double.TryParse(txtY1.Text, out double y1))
			{
				errMsgs.Add("y1: failed to parse as a number.");
			}
			if (!double.TryParse(txtX2.Text, out double x2))
			{
				errMsgs.Add("x2: failed to parse as a number.");
			}
			if (!double.TryParse(txtY2.Text, out double y2))
			{
				errMsgs.Add("y2: failed to parse as a number.");
			}
			if (!double.TryParse(txtD.Text, out double d))
			{
				errMsgs.Add("d: failed to parse as a number.");
			}

			if (!double.TryParse(txtCX.Text, out double cx))
			{
				errMsgs.Add("cx: failed to parse as a number.");
			}
			if (!double.TryParse(txtCY.Text, out double cy))
			{
				errMsgs.Add("cy: failed to parse as a number.");
			}
			if (!double.TryParse(txtR.Text, out double r))
			{
				errMsgs.Add("r: failed to parse as a number.");
			}
			if (r < 0)
			{
				errMsgs.Add("r: radius must be positive number.");
			}

			if (errMsgs.Count > 0) {
				txtResult.Text = string.Join("\n", errMsgs);
				return;
			}

			if (Equal(x1, x2))
			{
				IEnumerable<double> lines = Edge(x1, d);
				foreach (double k in lines)
				{
					string s = $"x={k}";
					txtResult.Text += (s + "/");
					txtResult.Text += $"({k},0)/{k},{height})" + Environment.NewLine;

					IEnumerable<Tuple<double, double>> points = Intersections(k, Tuple.Create(cx, cy, r));

					if (!points.Any())
					{
						txtResult.Text = "no intersection.";
						return;
					}

					txtResult.Text += string.Join(Environment.NewLine, points.Select(p => $"({p.Item1}, {p.Item2})")) + Environment.NewLine;
					txtResult.Text += "--------------------" + Environment.NewLine;
				}
			}
			else
			{
				IList<Tuple<double, double>> intersections = [];

				IEnumerable<Tuple<double, double>> lines = Edge(x1, y1, x2, y2, d);
				foreach (Tuple<double, double> line in lines)
				{
					string s = ToString(line);
					txtResult.Text += (s + "/");
					double min = 0;
					double max = width;
					txtResult.Text += $"({min},{line.Item1 * min + line.Item2})/{max},{line.Item1 * max + line.Item2})" + Environment.NewLine;

					IEnumerable<Tuple<double, double>> points = Intersections(line, Tuple.Create(cx, cy, r));

					if (!points.Any())
					{
						txtResult.Text = "no intersection.";
						return;
					}

					txtResult.Text += string.Join(Environment.NewLine, points.Select(p => $"({p.Item1}, {p.Item2})")) + Environment.NewLine;
					txtResult.Text += "--------------------" + Environment.NewLine;
				}
			}
		}

		private string ToString(Tuple<double, double> line)
		{
			char sign = line.Item2 < 0 ? '-' : '+';
			return $"y = {line.Item1} * x {sign} {line.Item2}";
		}

		private IEnumerable<Tuple<double, double>> Intersections(Tuple<double, double> line, Tuple<double, double, double> circle)
		{
			double a = line.Item1;
			double b = line.Item2;
			double cx = circle.Item1;
			double cy = circle.Item2;
			double r = circle.Item3;

			double d =
				Math.Pow(2 * a * (b - cy) - 2 * cx, 2)
				- 4 * (1 + Math.Pow(a, 2)) * (Math.Pow(cx, 2) + Math.Pow(b - cy, 2) - Math.Pow(r, 2));
			double root = Math.Sqrt(d);

			double x = ((2 * cx - 2 * a * (b - cy)) + root) / (2 * (1 + Math.Pow(a, 2)));
			if (Equal(d, 0))
			{
				yield return Tuple.Create(x, a * x + b);
			}
			else if (d < 0)
			{
				yield break;
			}
			else
			{
				yield return Tuple.Create(x, a * x + b);
				x = ((2 * cx - 2 * a * (b - cy)) - root) / (2 * (1 + Math.Pow(a, 2)));
				yield return Tuple.Create(x, a * x + b);
			}
		}

		private IEnumerable<Tuple<double, double>> Intersections(double k, Tuple<double, double, double> circle)
		{
			double cx = circle.Item1;
			double cy = circle.Item2;
			double r = circle.Item3;

			if (r < 0)
			{
				yield break;
			}
			else if (Equal(r, 0) && Equal(cx, k))
			{
				yield return Tuple.Create(cx, cy);
			}
			else if (Math.Abs(k - cx) > r)
			{
				yield break;
			}
			else if (Equal(Math.Abs(k - cx), r))
			{
				yield return Tuple.Create(k, cy);
			}
			else
			{
				double root = Math.Sqrt(Math.Pow(r,2) - Math.Pow(k - cx, 2));
				yield return Tuple.Create(k, cy + root);
				yield return Tuple.Create(k, cy - root);
			}
		}

		private IEnumerable<Tuple<double, double>> Edge(double x1, double y1, double x2, double y2, double d)
		{
			double a = (y2 - y1) / (x2 - x1);
			double b = (x2 * y1 - x1 * y2) / (x2 - x1);
			yield return new Tuple<double, double>(a, b + d * Math.Sqrt(Math.Pow(a, 2) + 1));
			yield return new Tuple<double, double>(a, b - d * Math.Sqrt(Math.Pow(a, 2) + 1));
		}

		private IEnumerable<double> Edge(double k, double d)
		{
			yield return k + d;
			yield return k - d;
		}
	}
}
