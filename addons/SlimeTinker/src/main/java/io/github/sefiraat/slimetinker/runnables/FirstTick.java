package io.github.sefiraat.slimetinker.runnables;

import io.github.sefiraat.slimetinker.SlimeTinker;
import io.github.sefiraat.slimetinker.utils.FoliaRunnable;

public class FirstTick extends FoliaRunnable {

    @Override
    public void run() {
        SlimeTinker.getInstance().getWorkbench().setupRecipes();
    }
}
