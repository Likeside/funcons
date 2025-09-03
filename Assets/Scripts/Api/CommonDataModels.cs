using UnityEngine;

[System.Serializable]
public class ApiImage
{
    public int id;
    public string documentId;
    public string name;
    public string alternativeText;
    public string caption;
    public int width;
    public int height;
    public string ext; // extension like .png
    public string url;
    public Texture2D texture; // Store the downloaded texture
}

[System.Serializable]
public class ApiSound
{
    public int id;
    public string documentId;
    public string name;
    public string ext; // extension like .mp3
    public string url;
    public AudioClip audioClip; // Store the downloaded audio
}

[System.Serializable]
public class ApkFile
{
    public string name;
    public string url;
    public string pathOnDisk; // store apk here on clients
}

[System.Serializable]
public class ApiVideo
{
    public string id;
    public string name;
    public string ext;
    public float size;
    public string url;
    public string pathOnDisk;
}

[System.Serializable]
public class ApiFile
{
    public int id;
    public string documentId;
    public string name;
    public string url;
    public string hash;
    public string ext;
    public string mime;
    public float size;
    // Other file properties as needed
}