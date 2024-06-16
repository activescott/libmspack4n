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
			var root = TestFilesPath;
            string[] files = Directory.GetFiles(root, "*.cab");
			Console.WriteLine("Found {0} test files...", files.Length);
			if (files.Length == 0)
			{
				throw new Exception(string.Format("Expected at least one test file but only found {0}.", files.Length));
			}
			foreach (var f in files)
			{
				Console.WriteLine(String.Format("exploding file {0}", f));
				ExplodeCab(f);
			}
        }

        [Fact(Skip= "This has never worked. Not sure why.")]
        public void CabinetSet()
        {
			//NO WORKY!
			var root = Path.Combine(TestFilesPath, "cabinetset");
			var cabFilename1  = Path.Combine(root, "Disk1.CAB");
			var cabFilename2 = Path.Combine(root, "Disk2.CAB");
			
			using (var cab1 = new MSCabinet(cabFilename1))
			using (var cab2 = new MSCabinet(cabFilename2))
			{
				cab1.Append(cab2);
				ExplodeCab(cab1, OutDir(cabFilename1));
			}
		}

		[Fact]
		public void LessMsiIssue194()
		{
            var root = Path.Combine(TestFilesPath, "lessmsi-issue-194-sibelius");
            var cabFilename1 = Path.Combine(root, "Data1.cab");
            var cabFilename2 = Path.Combine(root, "Data11.cab");

            using (var cab1 = new MSCabinet(cabFilename1))
            using (var cab2 = new MSCabinet(cabFilename2))
            {
                cab1.Append(cab2);
                ExplodeCab(cab1, OutDir(cabFilename1));
            }

        }

        private static void ExplodeCab(string cabinetFilename)
		{
			Console.WriteLine("Files in " + cabinetFilename + ":");
			try
			{
				using (var cab = new MSCabinet(cabinetFilename))
				{
					var outDir = OutDir(cabinetFilename);
					ExplodeCab(cab, outDir);
				}
			}
			catch (Exception e)
			{
				Console.WriteLine("ERROR! " + e.Message);
				throw new Exception("Error exploding cab", e);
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

		protected static string TestFilesPath
		{
			get
			{
				return Path.Combine(AppPath, "test_files");
			}
		}
		protected static string AppPath
		{
			get
			{
                var codeBase = new Uri(typeof(Basic).Assembly.CodeBase);
				var local = codeBase.LocalPath;
                return Path.GetDirectoryName(local);
            }
		}
	}
}
