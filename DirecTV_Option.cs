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
  public class DirecTV_Bool_Option
  {

    #region Members

    private string _tag = "";
    private bool _value = false;

    #endregion Members

    #region Constructors

    public DirecTV_Bool_Option(string tag)
    {
      _tag = tag;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets and set the option value
    /// </summary>
    public bool Value
    {
      get { return _value; }
      set { _value = value; }
    }

    #endregion Properties

    /// <summary>
    /// Save this option
    /// </summary>
    public void Persist()
    {
      TvBusinessLayer layer = new TvBusinessLayer();

      Setting setting_option = layer.GetSetting("DirecTV_SHEF_" + _tag);
      setting_option.Value = _value.ToString();
      setting_option.Persist();
    }

    /// <summary>
    /// Load this option
    /// </summary>
    /// <param name="ordinal"></param>
    public void Load()
    {
      TvBusinessLayer layer = new TvBusinessLayer();

      try
      {
        _value = bool.Parse(layer.GetSetting("DirecTV_SHEF_" + _tag).Value);
      }
      catch (Exception)
      {
        _value = false;
      }
    }
  }
}
