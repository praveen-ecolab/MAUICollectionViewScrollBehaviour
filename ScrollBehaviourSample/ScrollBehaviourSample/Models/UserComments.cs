using ScrollBehaviourSample.Common;

using Newtonsoft.Json;
using System;

namespace ScrollBehaviourSample.Models
{
    public class UserComments : BindableBase
    {
        [JsonProperty(CommentResponseJSONPropertyMapper.CommentTimestamp)]
        public DateTime CommentTimestamp
        {
            get;
            set;
        }
        [JsonProperty(CommentResponseJSONPropertyMapper.CommentUser)]
        public string CommentUser
        {
            get;
            set;
        }

        [JsonProperty(CommentResponseJSONPropertyMapper.CommentText)]
        public string CommentText
        {
            get;
            set;
        }

        [JsonProperty(CommentResponseJSONPropertyMapper.CommentImageName)]
        public string ImageFileName
        {
            get;
            set;
        }

        [JsonIgnore]
        public int Key { get; set; }

        [JsonIgnore]
        public string ChecklistPK { get; set; }
        [JsonIgnore]
        public int QuestionPK { get; set; }

        private string photoLocalPath;

        [JsonIgnore]
        public string PhotoLocalPath
        {
            get { return photoLocalPath; }
            set
            {
                PhotoLocalPathView = value;
                photoLocalPath = value;
                RaisePropertyChanged(nameof(PhotoLocalPath));
            }
        }

        private string photoLocalPathView;

        [JsonIgnore]
        public string PhotoLocalPathView
        {
            get { return photoLocalPathView; }
            set
            {
                photoLocalPathView = Convert(value);
                RaisePropertyChanged(nameof(PhotoLocalPathView));
            }
        }

        private string Convert(string value)
        {
            try
            {
                if (!string.IsNullOrEmpty(value))
                {
                    string commentPhotoPhysicalPath = value;
                    if (DeviceInfo.Current.Platform == DevicePlatform.Android)
                    {
                        var fileName = Path.GetFileName(commentPhotoPhysicalPath);
                        var directory = Path.GetDirectoryName(commentPhotoPhysicalPath);
                        var thumbPath = Path.Combine(directory, fileName);
                        return thumbPath;
                    }
                    else if (DeviceInfo.Current.Platform == DevicePlatform.iOS)
                    {
                        return value;
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return null;
        }
    }
}
