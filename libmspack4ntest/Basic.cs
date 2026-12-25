using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using LibMSPackN;
using Xunit;

namespace LibMSPackNTest
{
	public class Basic
	{
        [Fact]
        public void ExplodeAllTestCabs()
        {
            IEnumerable<string> files = Directory.GetFiles(AppPath, "*.cab");
            foreach (var f in files)
                ExplodeCab(f);
        }

        [Fact(Skip= "This has never worked. Not sure why.")]
        public void CabinetSet()
        {
			//NO WORKY!
			var root = Path.Combine(AppPath, "cabinetset");
			var cabFilename1  = Path.Combine(root, "Disk1.CAB");
			var cabFilename2 = Path.Combine(root, "Disk2.CAB");
			
			using (var cab1 = new MSCabinet(cabFilename1))
			using (var cab2 = new MSCabinet(cabFilename2))
			{
				cab1.Append(cab2);
				ExplodeCab(cab1, OutDir(cabFilename1));
			}
			Console.ReadLine();
		}

		[Fact]
		public void CabinetSetWithEmptyDiskNames()
		{
			// Like Data1.cab and Data11.cab in the MSI from activescott/lessmsi#194, the header's szDiskNext and szDiskPrev strings are empty. b.txt spans both cabinets.
			var root = Path.Combine(AppPath, "cabinetset-emptyinfo");
			var outDir = OutDir("emptyinfo1.cab");
			var cab2 = new MSCabinet(Path.Combine(root, "emptyinfo2.cab"));
			using (var cab1 = new MSCabinet(Path.Combine(root, "emptyinfo1.cab")))
			{
				cab1.Append(cab2);
				// Closing cab1 frees the whole set, so cab2 must not close itself too.
				GC.SuppressFinalize(cab2);
				ExplodeCab(cab1, outDir);
			}
			Assert.Equal("first file\r\n", File.ReadAllText(Path.Combine(outDir, "a.txt")));
			Assert.Equal("second file, split across both cabinets\r\n", File.ReadAllText(Path.Combine(outDir, "b.txt")));
			Assert.Equal("third file\r\n", File.ReadAllText(Path.Combine(outDir, "c.txt")));
		}

		private static void ExplodeCab(string cabinetFilename)
		{
			Console.WriteLine("Files in " + cabinetFilename + ":");
			try
			{
				using (var cab = new LibMSPackN.MSCabinet(cabinetFilename))
				{
					var outDir = OutDir(cabinetFilename);
					ExplodeCab(cab, outDir);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("ERROR! " + e.Message);
			}
			Console.WriteLine("");
			Console.WriteLine("");
		}

		private static string OutDir(string cabinetFilename)
		{
			var outDir = Path.Combine(AppPath, "test_output");
			outDir = Path.Combine(outDir, Path.GetFileName(cabinetFilename).Replace(".cab", "_cab"));
			return outDir;
		}

		private static void ExplodeCab(MSCabinet cab, string outDir)
		{
			Directory.CreateDirectory(outDir);
			foreach (var file in cab.GetFiles())
			{
				var extractPath = Path.Combine(outDir, file.Filename);
				Console.WriteLine(" Extracting {0} to {1}.", file.Filename, extractPath);
				file.ExtractTo(extractPath);
			}
		}

		protected static string AppPath
		{
			get
			{
				// CodeBase, not Location: xunit shadow-copies the dll, and the cabinets are not copied with it.
				string path = new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;
				path = Path.GetDirectoryName(path);
				return path;
			}
		}
	}
}
