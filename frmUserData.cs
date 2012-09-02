using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JDP {
	partial class frmUserData : Form {
		public frmUserData(string action) {
			InitializeComponent();
			ControlBox = false;
			Text = action + " User Data";
		}

		public string UserDataString {
			get {
				return txtUserData.Text;
			}
			set {
				txtUserData.Text = value;
			}
		}

		private void txtUserData_KeyDown(object sender, KeyEventArgs e) {
			if (e.KeyCode == Keys.Enter) {
				btnOK.PerformClick();
			}
		}
	}
}