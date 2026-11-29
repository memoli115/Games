using UnityEngine;
using UnityEngine.AddressableAssets;

public static class FirebaseAddressablesFix
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitFirebaseTransform()
    {
        Addressables.InternalIdTransformFunc = location =>
        {
            string url = location.InternalId;

            if (url.StartsWith("https://firebasestorage.googleapis.com"))
            {
                // Yanlýþlýkla oluþan çift çizgiyi tek çizgiye düþür (/o// -> /o/)
                url = url.Replace("/o//", "/o/");

                // En sona ?alt=media ekle
                if (!url.Contains("?alt=media"))
                {
                    url += "?alt=media";
                }
            }

            return url;
        };
    }
}