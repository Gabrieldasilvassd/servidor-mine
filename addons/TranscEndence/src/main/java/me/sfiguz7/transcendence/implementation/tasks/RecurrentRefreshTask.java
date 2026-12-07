package me.sfiguz7.transcendence.implementation.tasks;

import me.sfiguz7.transcendence.TranscEndence;
import me.sfiguz7.transcendence.implementation.items.items.Daxi;
import org.bukkit.Bukkit;
import org.bukkit.entity.Player;

public class RecurrentRefreshTask implements Runnable {

    @Override
    public void run() {
        // servidor-mine (Folia): cada jogador na thread dele
        for (Player p : Bukkit.getOnlinePlayers()) {
            p.getScheduler().run(TranscEndence.getInstance(), task -> {
                if (p.isValid() && !p.isDead() && !TranscEndence.getRegistry().getToggledPlayers().contains(p.getUniqueId())) {
                    Daxi.reapplyEffects(p);
                }
            }, null);
        }
    }

}
