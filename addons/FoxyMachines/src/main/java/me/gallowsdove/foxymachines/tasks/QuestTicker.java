package me.gallowsdove.foxymachines.tasks;

import io.github.thebusybiscuit.slimefun4.utils.SlimefunUtils;
import me.gallowsdove.foxymachines.FoxyMachines;
import me.gallowsdove.foxymachines.Items;
import me.gallowsdove.foxymachines.utils.QuestUtils;
import org.bukkit.Bukkit;
import org.bukkit.entity.Player;

import java.util.concurrent.ThreadLocalRandom;

public class QuestTicker implements Runnable{
    @Override
    public void run() {
        ThreadLocalRandom random = ThreadLocalRandom.current();

        if (random.nextInt(120) == 66) {
            // servidor-mine (Folia): inventario de cada jogador lido na thread dele
            for (Player p: Bukkit.getOnlinePlayers()) {
                p.getScheduler().run(FoxyMachines.getInstance(), task -> {
                    if (SlimefunUtils.containsSimilarItem(p.getInventory(), Items.CURSED_SWORD, false)) {
                        QuestUtils.sendQuestLine(p, Items.CURSED_SWORD);
                    } else if (SlimefunUtils.containsSimilarItem(p.getInventory(), Items.CELESTIAL_SWORD, false)) {
                        QuestUtils.sendQuestLine(p, Items.CELESTIAL_SWORD);
                    }
                }, null);
            }
        }
    }
}