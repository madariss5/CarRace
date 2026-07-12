using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.UI
{
  /// <summary>
  /// Opens Overtake legal pages in the device browser.
  /// </summary>
  public sealed class LegalLinkOpener : MonoBehaviour
  {
    public void OpenTerms()
    {
      Open(OvertakeLegalUrls.Terms);
    }

    public void OpenPrivacy()
    {
      Open(OvertakeLegalUrls.Privacy);
    }

    static void Open(string url)
    {
      if (string.IsNullOrEmpty(url))
      {
        return;
      }

      Application.OpenURL(url);
    }
  }
}
