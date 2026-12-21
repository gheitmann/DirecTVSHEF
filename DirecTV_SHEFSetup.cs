#region Copyright (C) 2005-2011 Team MediaPortal

// Copyright (C) 2005-2011 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.

#endregion

using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TvLibrary.Log;
using TvEngine;
using TvControl;
using TvDatabase;

using System.Net;

namespace SetupTv.Sections
{
 // [CLSCompliant(false)]
  public partial class DirecTV_SHEFSetup : SetupTv.SectionSettings
  {
    #region Properties

    // Receiver 1
    public string ReceiverDescription1
    {
      get { return tbDescription1.Text; }
      set { tbDescription1.Text = value; }
    }

    public string ReceiverCardId1
    {
      get { return tbCardId1.Text; }
      set { tbCardId1.Text = value; }
    }

    public string ReceiverIPAddress1
    {
      get { return tbIPAddress1.Text; }
      set { tbIPAddress1.Text = value; }
    }

    // Receiver 2
    public string ReceiverDescription2
    {
      get { return tbDescription2.Text; }
      set { tbDescription2.Text = value; }
    }

    public string ReceiverCardId2
    {
      get { return tbCardId2.Text; }
      set { tbCardId2.Text = value; }
    }

    public string ReceiverIPAddress2
    {
      get { return tbIPAddress2.Text; }
      set { tbIPAddress2.Text = value; }
    }

    // Receiver 3
    public string ReceiverDescription3
    {
      get { return tbDescription3.Text; }
      set { tbDescription3.Text = value; }
    }

    public string ReceiverCardId3
    {
      get { return tbCardId3.Text; }
      set { tbCardId3.Text = value; }
    }

    public string ReceiverIPAddress3
    {
      get { return tbIPAddress3.Text; }
      set { tbIPAddress3.Text = value; }
    }

    // Receiver 4
    public string ReceiverDescription4
    {
      get { return tbDescription4.Text; }
      set { tbDescription4.Text = value; }
    }

    public string ReceiverCardId4
    {
      get { return tbCardId4.Text; }
      set { tbCardId4.Text = value; }
    }

    public string ReceiverIPAddress4
    {
      get { return tbIPAddress4.Text; }
      set { tbIPAddress4.Text = value; }
    }

    // Options
    public bool ManagePower
    {
      get { return cbManagePower.Checked; }
      set { cbManagePower.Checked = value; }
    }
    #endregion Properties

    #region Constructor

    public DirecTV_SHEFSetup()
    {
      InitializeComponent();
    }

    #endregion Constructor

    #region SetupTv.SectionSettings

    public override void OnSectionDeActivated()
    {
      Log.Info("DirecTV_SHEF: Configuration deactivated");

      DirecTV_SHEF.Receiver1.Set(ReceiverDescription1, ReceiverCardId1, ReceiverIPAddress1);
      DirecTV_SHEF.Receiver2.Set(ReceiverDescription2, ReceiverCardId2, ReceiverIPAddress2);
      DirecTV_SHEF.Receiver3.Set(ReceiverDescription3, ReceiverCardId3, ReceiverIPAddress3);
      DirecTV_SHEF.Receiver4.Set(ReceiverDescription4, ReceiverCardId4, ReceiverIPAddress4);
      DirecTV_SHEF.ManagePower.Value = ManagePower;

      DirecTV_SHEF.SaveSettings();

      base.OnSectionDeActivated();
    }

    public override void OnSectionActivated()
    {
      Log.Info("DirecTV_SHEF: Configuration activated");
      DirecTV_SHEF.LoadSettings();

      ReceiverDescription1 = DirecTV_SHEF.Receiver1.Description;
      ReceiverCardId1 = DirecTV_SHEF.Receiver1.CardId;
      ReceiverIPAddress1 = DirecTV_SHEF.Receiver1.IPAddress;

      ReceiverDescription2 = DirecTV_SHEF.Receiver2.Description;
      ReceiverCardId2 = DirecTV_SHEF.Receiver2.CardId;
      ReceiverIPAddress2 = DirecTV_SHEF.Receiver2.IPAddress;

      ReceiverDescription3 = DirecTV_SHEF.Receiver3.Description;
      ReceiverCardId3 = DirecTV_SHEF.Receiver3.CardId;
      ReceiverIPAddress3 = DirecTV_SHEF.Receiver3.IPAddress;

      ReceiverDescription4 = DirecTV_SHEF.Receiver4.Description;
      ReceiverCardId4 = DirecTV_SHEF.Receiver4.CardId;
      ReceiverIPAddress4 = DirecTV_SHEF.Receiver4.IPAddress;

      ManagePower = DirecTV_SHEF.ManagePower.Value;

      base.OnSectionActivated();
    }

    #endregion SetupTv.SectionSettings

    private void TestReceiver(string ipAddress)
    {
      if (ipAddress.Length == 0)
      {
        MessageBox.Show(
          this,
          "You must specify the address of the DirecTV Receiver",
          "Missing address",
          MessageBoxButtons.OK,
          MessageBoxIcon.Exclamation);

        return;
      }

      try
      {
        MessageBox.Show(
          this,
          "Turn off your DirecTV Receiver and we'll turn it back on for you",
          "DirecTV receiver communication test",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information);
        
        HttpWebRequest req = (HttpWebRequest)HttpWebRequest.Create("http://" + ipAddress + ":8080/remote/processKey?key=poweron");
        StreamReader reader = new StreamReader(req.GetResponse().GetResponseStream());
        reader.ReadToEnd();

        MessageBox.Show(
          this,
          "Your DirecTV receiver should have turned on",
          "DirecTV receiver communication ok",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information);
      }
      catch (Exception ex)
      {
        Log.Error("DirecTV_SHEF - Config Test: {0}", ex.Message);

        MessageBox.Show(
          this,
          "Could not successfully communicate with your DirecTV receiver:\n\n" + ex.Message,
          "DirecTV receiver communication failed",
          MessageBoxButtons.OK,
          MessageBoxIcon.Error);
      }
    }

    private void bTest1_Click(object sender, EventArgs e)
    {
      TestReceiver(tbIPAddress1.Text.Trim());
    }

    private void bTest2_Click(object sender, EventArgs e)
    {
      TestReceiver(tbIPAddress2.Text.Trim());
    }

    private void bTest3_Click(object sender, EventArgs e)
    {
      TestReceiver(tbIPAddress3.Text.Trim());
    }

    private void bTest4_Click(object sender, EventArgs e)
    {
      TestReceiver(tbIPAddress4.Text.Trim());
    }
  }
}