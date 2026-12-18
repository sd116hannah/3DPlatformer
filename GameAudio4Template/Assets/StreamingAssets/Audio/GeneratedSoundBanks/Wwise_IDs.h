/////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Audiokinetic Wwise generated include file. Do not edit.
//
/////////////////////////////////////////////////////////////////////////////////////////////////////

#ifndef __WWISE_IDS_H__
#define __WWISE_IDS_H__

#include <AK/SoundEngine/Common/AkTypes.h>

namespace AK
{
    namespace EVENTS
    {
        static const AkUniqueID JUMPPAD_BOUNCE = 155015579U;
        static const AkUniqueID PLAY_AMBIENCE = 278617630U;
        static const AkUniqueID PLAY_AMBIENCE_WIND = 1913801107U;
        static const AkUniqueID PLAY_COLLECTIBLE = 661747096U;
        static const AkUniqueID PLAY_GAMEPLAY_MUSIC_SWITCH = 3847527849U;
        static const AkUniqueID PLAY_LOSE_MUSIC_PLAYLIST = 3110276302U;
        static const AkUniqueID PLAY_MAIN_MENU_MUSIC_PLAYLIST = 1006158006U;
        static const AkUniqueID PLAY_MOVING_PLATFORM = 2794454978U;
        static const AkUniqueID PLAY_PAINTBALL_IMPACT = 4268542554U;
        static const AkUniqueID PLAY_SPATIALAUDIO = 1887133776U;
        static const AkUniqueID PLAY_TARGET_HIT = 2284489407U;
        static const AkUniqueID PLAY_TARGET_SPAWN = 1211571053U;
        static const AkUniqueID PLAY_UI_CLICK = 1749424733U;
        static const AkUniqueID PLAY_WAVES = 374167564U;
        static const AkUniqueID PLAY_WIN_MUSIC_PLAYLIST = 567309981U;
        static const AkUniqueID PLAYER_LAND = 3629196698U;
        static const AkUniqueID STOP_AMBIENCE = 2477713992U;
        static const AkUniqueID THUNDERSHOTA_BEGIN = 1553148048U;
        static const AkUniqueID THUNDERSHOTA_END = 2119183764U;
        static const AkUniqueID THUNDERSHOTA_INTERRUPT = 1763899454U;
        static const AkUniqueID THUNDERSHOTB_INTERRUPT = 4175013913U;
        static const AkUniqueID THUNDERSHOTB_PLAYSEQUENCE = 2469054401U;
    } // namespace EVENTS

    namespace STATES
    {
        namespace GAMESTATE
        {
            static const AkUniqueID GROUP = 4091656514U;

            namespace STATE
            {
                static const AkUniqueID GAMEPLAY = 89505537U;
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID PAUSED = 319258907U;
            } // namespace STATE
        } // namespace GAMESTATE

        namespace LOCATION
        {
            static const AkUniqueID GROUP = 1176052424U;

            namespace STATE
            {
                static const AkUniqueID CAVE = 4122393694U;
                static const AkUniqueID JUNGLE = 219304270U;
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID VOID = 3370470011U;
            } // namespace STATE
        } // namespace LOCATION

        namespace WIND
        {
            static const AkUniqueID GROUP = 1537061107U;

            namespace STATE
            {
                static const AkUniqueID NONE = 748895195U;
                static const AkUniqueID WIND_HIGH = 922016958U;
                static const AkUniqueID WIND_LOW = 190635784U;
                static const AkUniqueID WIND_MED = 828332428U;
            } // namespace STATE
        } // namespace WIND

    } // namespace STATES

    namespace SWITCHES
    {
        namespace MUSIC_SWITCH
        {
            static const AkUniqueID GROUP = 2724869341U;

            namespace SWITCH
            {
                static const AkUniqueID MUSIC_PLATFORM1 = 1989136617U;
                static const AkUniqueID MUSIC_PLATFORM2 = 1989136618U;
                static const AkUniqueID MUSIC_PLATFORM3 = 1989136619U;
            } // namespace SWITCH
        } // namespace MUSIC_SWITCH

    } // namespace SWITCHES

    namespace GAME_PARAMETERS
    {
        static const AkUniqueID JUMPPADCOUNTER = 3254916944U;
        static const AkUniqueID PAUSEMENU = 3494343696U;
        static const AkUniqueID PLAYERSCORE = 5005252U;
        static const AkUniqueID PLAYERSPEED = 1493153371U;
    } // namespace GAME_PARAMETERS

    namespace BANKS
    {
        static const AkUniqueID INIT = 1355168291U;
        static const AkUniqueID MASTER = 4056684167U;
    } // namespace BANKS

    namespace BUSSES
    {
        static const AkUniqueID AMBIENCE = 85412153U;
        static const AkUniqueID MASTER_AUDIO_BUS = 3803692087U;
        static const AkUniqueID MUSIC = 3991942870U;
        static const AkUniqueID MUSIC_GAMEPLAY = 620878633U;
        static const AkUniqueID MUSIC_LOSE = 3736367630U;
        static const AkUniqueID MUSIC_MENU = 1598298728U;
        static const AkUniqueID MUSIC_WIN = 2682680661U;
        static const AkUniqueID PAINTBALL_IMPACT = 3075635753U;
        static const AkUniqueID SFX = 393239870U;
        static const AkUniqueID SFX_COLLECTIBLE = 2699936517U;
        static const AkUniqueID SFX_ENEMIES = 2624074123U;
        static const AkUniqueID SFX_MOVINGPLATFORM = 1850590370U;
        static const AkUniqueID SFX_PLAYER = 217780010U;
        static const AkUniqueID SFX_TARGET = 3050876598U;
        static const AkUniqueID SFX_WEAPON = 3041765381U;
        static const AkUniqueID UI = 1551306167U;
    } // namespace BUSSES

    namespace AUX_BUSSES
    {
        static const AkUniqueID REVERB_ROOM_LARGE = 1699010785U;
        static const AkUniqueID REVERB_ROOM_SMALL = 3477108777U;
    } // namespace AUX_BUSSES

    namespace AUDIO_DEVICES
    {
        static const AkUniqueID NO_OUTPUT = 2317455096U;
        static const AkUniqueID SYSTEM = 3859886410U;
    } // namespace AUDIO_DEVICES

}// namespace AK

#endif // __WWISE_IDS_H__
