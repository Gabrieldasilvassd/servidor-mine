package com.github.drakescraft_labs.mobcapturer.adapters.mobs;

import java.util.List;

import javax.annotation.Nonnull;
import javax.annotation.ParametersAreNonnullByDefault;

import com.google.gson.JsonObject;

import org.bukkit.ChatColor;
import org.bukkit.entity.LivingEntity;
import org.bukkit.entity.MagmaCube;
import org.bukkit.entity.Slime;

import com.github.drakescraft_labs.mobcapturer.adapters.MobAdapter;

// servidor-mine: no 26.x MagmaCube nao herda mais de Slime (os dois sao AbstractCubeMob, que nao existe no 1.21);
// o tamanho e lido/gravado pelo tipo concreto, que funciona nas duas versoes.
public class SlimeAdapter<T extends LivingEntity> implements MobAdapter<T> {

    private final Class<T> entityClass;

    public SlimeAdapter(@Nonnull Class<T> entityClass) {
        this.entityClass = entityClass;
    }

    @Nonnull
    @Override
    public List<String> getLore(@Nonnull JsonObject json) {
        List<String> lore = MobAdapter.super.getLore(json);

        lore.add(ChatColor.GRAY + "Size: " + ChatColor.WHITE + json.get("size").getAsInt());

        return lore;
    }

    @Override
    @ParametersAreNonnullByDefault
    public void apply(T entity, JsonObject json) {
        MobAdapter.super.apply(entity, json);

        int size = json.get("size").getAsInt();
        if (entity instanceof MagmaCube cube) {
            cube.setSize(size);
        } else {
            ((Slime) entity).setSize(size);
        }
    }

    @Nonnull
    @Override
    public JsonObject saveData(@Nonnull T entity) {
        JsonObject json = MobAdapter.super.saveData(entity);

        json.addProperty("size", entity instanceof MagmaCube cube ? cube.getSize() : ((Slime) entity).getSize());

        return json;
    }

    @Nonnull
    @Override
    public Class<T> getEntityClass() {
        return entityClass;
    }

}
