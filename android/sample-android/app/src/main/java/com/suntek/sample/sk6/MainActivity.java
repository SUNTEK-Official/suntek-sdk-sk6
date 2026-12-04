package com.suntek.sample.sk6;

import android.app.Activity;
import android.os.Bundle;
import android.widget.TextView;
import com.sdkapi.api.SdkApi;

public class MainActivity extends Activity {
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        SdkApi.newInstance(getApplicationContext());
        TextView view = new TextView(this);
        view.setText("SUNTEK SK6 Android SDK Ready");
        setContentView(view);
    }
}
