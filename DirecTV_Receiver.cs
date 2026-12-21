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
using System.Text;
using TvDatabase;
using TvLibrary.Log;

namespace TvEngine
{
  public class DirecTV_Receiver
  {

    #region Members

    private string _description = "";
    private string _cardId = "";
    private string _ipAddress = "";

    #endregion Members

    #region Constructors

    public DirecTV_Receiver()
    {
    }

    public DirecTV_Receiver(string description, string cardId, string ipAddress)
    {
      _description = description;
      _cardId = cardId;
      _ipAddress = ipAddress;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// returns a description of the receiver
    /// </summary>
    public string Description
    {
      get { return _description; }
    }

    /// <summary>
    /// returns the card Id mapped to the receiver
    /// </summary>
    public string CardId
    {
      get { return _cardId; }
    }

    /// <summary>
    /// returns the IP address of the receiver
    /// </summary>
    public string IPAddress
    {
      get { return _ipAddress; }
    }

    #endregion Properties

    /// <summary>
    /// Sets all parameters for this receiver
    /// </summary>
    /// <param name="description"></param>
    /// <param name="cardId"></param>
    /// <param name="ipAddress"></param>
    public void Set(string description, string cardId, string ipAddress)
    {
      _description = description;
      _cardId = cardId;
      _ipAddress = ipAddress;
    }

    /// <summary>
    /// Save this receiver data in TV settings, index the setting using the specified ordinal
    /// </summary>
    public void PersistAs(string ordinal)
    {
      TvBusinessLayer layer = new TvBusinessLayer();

      Setting setting_description = layer.GetSetting("DirecTV_SHEF_ReceiverDescription" + ordinal);
      setting_description.Value = _description;
      setting_description.Persist();

      Setting setting_cardId = layer.GetSetting("DirecTV_SHEF_ReceiverCardId" + ordinal);
      setting_cardId.Value = _cardId;
      setting_cardId.Persist();

      Setting setting_ipAddress = layer.GetSetting("DirecTV_SHEF_ReceiverIPAddress" + ordinal);
      setting_ipAddress.Value = _ipAddress;
      setting_ipAddress.Persist();
    }

    /// <summary>
    /// Load this receiver from TV settings, index the setting using the specified ordinal
    /// </summary>
    /// <param name="ordinal"></param>
    public void LoadFrom(string ordinal)
    {
      TvBusinessLayer layer = new TvBusinessLayer();

      _description = layer.GetSetting("DirecTV_SHEF_ReceiverDescription" + ordinal).Value;
      _cardId = layer.GetSetting("DirecTV_SHEF_ReceiverCardId" + ordinal).Value;
      _ipAddress = layer.GetSetting("DirecTV_SHEF_ReceiverIPAddress" + ordinal).Value;
    }

  }
}
