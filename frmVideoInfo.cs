using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace JDP {
	partial class frmVideoInfo : Form {
		MPEG4FrameModifier _mp4Mod;

		public frmVideoInfo(MPEG4FrameModifier mp4Mod) {
			InitializeComponent();
			_mp4Mod = mp4Mod;
		}

		private void frmVideoInfo_Load(object sender, EventArgs e) {
			txtInfo.Text = _mp4Mod.GenerateStats();
			txtInfo.SelectionStart = 0;
		}

		private void btnWriteFrameList_Click(object sender, EventArgs e) {
			SaveFileDialog fileDlg = new SaveFileDialog();
			DialogResult dlgRes;

			fileDlg.Title = "Write Frame List";
			fileDlg.Filter = "Text files (*.txt)|*.txt";

			dlgRes = fileDlg.ShowDialog();
			if (dlgRes == DialogResult.OK) {
				try {
					StreamWriter sw = new StreamWriter(fileDlg.FileName);
					_mp4Mod.DumpFrameList(sw);
					sw.Close();

					MessageBox.Show("Done writing frame list.", "Done", MessageBoxButtons.OK,
						MessageBoxIcon.Information);
				}
				catch {
					MessageBox.Show("Unable to write frame list.", "Error", MessageBoxButtons.OK,
						MessageBoxIcon.Error);
				}
			}
		}
	}
}