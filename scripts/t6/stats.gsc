#include common_scripts\utility;
#include maps\mp\_utility;

init()
{
    SetDvar( "sv_cheats", 1 );
    SetDvar( "ai_disableSpawn", 1 );
    SetDvar( "magic_chest_movable", 0 );
    
    SetDvar( "bt_player",       0 );
    SetDvar( "bt_amount",       1000 );
    SetDvar( "bt_multiplier",   1 );

    level thread debug_player_stats();
    level.player_out_of_playable_area_monitor = false;
}

debug_player_stats()
{
    while ( true )
    {
        wait 1;
        level.player_out_of_playable_area_monitor = false;

        id = GetDvarInt( "bt_player" );
        players = GetPlayers();

        for ( i = 0; i < players.size; i++ )
        {
            player = players[i];

            if ( i != id )
            {
                player reset_stats();
                continue;
            }

            player set_stats();
        }
    }
}

reset_stats()
{
    self.score = 500;
    self.kills = 0;
    self.downs = 0;
    self.revives = 0;
}

set_stats()
{
    amount = GetDvarInt( "bt_amount" );
    multiplier = GetDvarInt( "bt_multiplier" );
    value = ( amount * multiplier ) + 1;

    self.score = value;
    value++;

    self.kills = value;
    value++;

    self.downs = value;
    value++;

    self.revives = value;
}