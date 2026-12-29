using Android.App;
using Android.Database.Sqlite;
using Android.OS;
using Android.Util;
using LeisureTime_Service.Data;

namespace LeisureTime_Service;

[Activity(Label = "@string/app_name", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override async void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(Resource.Layout.activity_main);

        var applicationContext = ApplicationContext ?? this;
        try
        {
            await Task.Run(() =>
            {
                using var database = new LeisureTimeDatabase(applicationContext);
                _ = database.WritableDatabase;
            });
        }
        catch (SQLiteException exception)
        {
            Log.Error(nameof(MainActivity), exception.ToString());
        }
    }
}
