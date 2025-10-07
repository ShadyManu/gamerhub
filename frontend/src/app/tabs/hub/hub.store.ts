import {
  patchState,
  signalStore,
  withComputed,
  withMethods,
  withProps,
  withState,
} from '@ngrx/signals';
import { computed, inject, InjectionToken } from '@angular/core';
import { RoomPreview } from 'src/shared/interfaces/room.interfaces';
import {
  Session,
  SessionFileResource,
  SessionPreview,
  SessionPreviewResponse,
} from 'src/shared/interfaces/session.interfaces';
import { WillParticipateEnum } from 'src/shared/interfaces/backend.interfaces';
import {
  Message,
  MessageCollection,
  SessionUser,
} from 'src/shared/interfaces/chat.interfaces';
import { UserStore } from '../user/user.store';
import { Poll } from 'src/shared/interfaces/poll.interfaces';

type HubState = {
  isEditModalOpen: boolean;
  createdRoomPreviews: RoomPreview[];
  joinedRoomPreviews: RoomPreview[];

  isCreateSessionModalOpen: boolean;
  sessionPreviewsResponse: SessionPreviewResponse[];

  session: Session | null;

  messageCollection: MessageCollection | null;
};

const initialState: HubState = {
  isEditModalOpen: false,
  createdRoomPreviews: [],
  joinedRoomPreviews: [],

  isCreateSessionModalOpen: false,
  sessionPreviewsResponse: [],

  session: null,

  messageCollection: null,
};

const HUB_STATE = new InjectionToken<HubState>('HubState', {
  factory: () => initialState,
});

export const HubStore = signalStore(
  withState(() => inject(HUB_STATE)),
  withProps(() => ({
    userStore: inject(UserStore),
  })),
  withProps((store) => ({})),
  withProps((store) => ({})),
  withComputed((store) => ({
    filteredSessionPreviewsResponse: computed(() => {
      const currentDate = new Date().getTime();

      return store
        .sessionPreviewsResponse()
        .map((response) => {
          return {
            ...response,
            sessions: response.sessions
              .filter((session) => {
                return session.machineStartDateTime >= currentDate;
              })
              .sort((a, b) => {
                return a.machineStartDateTime - b.machineStartDateTime;
              }),
          };
        })
        .sort((a, b) => {
          return new Date(a.day).getTime() - new Date(b.day).getTime();
        });
    }),
    messages: computed(() => {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return [];

      const usersInsideChat = messageCollection.users;
      return messageCollection.messages.map((message) => {
        return {
          ...message,

          profilePicture:
            usersInsideChat.find(
              (user) =>
                user.username.toLowerCase() === message.username.toLowerCase(),
            )?.profilePicture ?? 'assets/images/default-avatar.png',
          isMe:
            message.username.toLowerCase() ===
            store.userStore.username()?.toLowerCase(),
          isRead: message.isRead ?? false,
        };
      });
    }),
    lastMessage: computed(() => {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return null;

      const messages = messageCollection.messages;
      if (messages.length === 0) return null;

      const lastMessage = messages[messages.length - 1];
      lastMessage.profilePicture =
        messageCollection.users.find(
          (u) =>
            u.username.toLowerCase() === lastMessage.username.toLowerCase(),
        )?.profilePicture ?? 'assets/images/default-avatar.png';
      return lastMessage;
    }),
    unreadMessages: computed(() => {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return false;

      return (
        messageCollection.messages.filter((message) => !message.isRead).length >
        0
      );
    }),
    polls: computed(() => {
      const polls = store.session()?.polls;
      if (!polls) return [];

      return polls.map((poll) => {
        const numberOfOptions = poll.options.length;
        return {
          ...poll,
          options: poll.options.map((option) => {
            const optionAnswersCount = option.answers.length;
            return {
              ...option,
              percentage: numberOfOptions
                ? Math.round((optionAnswersCount / numberOfOptions) * 100)
                : 0,
            };
          }),
        };
      });
    }),
  })),
  withMethods((store) => ({
    openEditModal() {
      patchState(store, { isEditModalOpen: true });
    },
    closeEditModal() {
      patchState(store, { isEditModalOpen: false });
    },
    setCreatedRoomPreviews(createdRoomPreviews: RoomPreview[]) {
      patchState(store, { createdRoomPreviews });
    },
    editRoomPreview(roomPreview: RoomPreview) {
      patchState(store, {
        createdRoomPreviews: store
          .createdRoomPreviews()
          .map((room) => (room.id === roomPreview.id ? roomPreview : room)),
      });
    },
    removeCreatedRoomPreview(roomId: string) {
      patchState(store, {
        createdRoomPreviews: store
          .createdRoomPreviews()
          .filter((room) => room.id !== roomId),
      });
    },
    setJoinedRoomPreviews(joinedRoomPreviews: RoomPreview[]) {
      patchState(store, { joinedRoomPreviews });
    },
    removeJoinedRoomPreview(roomId: string) {
      patchState(store, {
        joinedRoomPreviews: store
          .joinedRoomPreviews()
          .filter((room) => room.id !== roomId),
      });
    },
    openCreateSessionModal() {
      patchState(store, { isCreateSessionModalOpen: true });
    },
    closeCreateSessionModal() {
      patchState(store, { isCreateSessionModalOpen: false });
    },
    setSessionPreviews(sessionPreviewsResponse: SessionPreviewResponse[]) {
      const sessionPreviewsUpdated = sessionPreviewsResponse.map((response) => {
        return {
          day: new Date(response.day).toDateString(),
          sessions: response.sessions.map((s) => {
            return {
              ...s,
              willParticipate: s.willParticipate ?? WillParticipateEnum.Pending,
              machineStartDateTime: Date.parse(s.startDate),
            };
          }),
        };
      });
      patchState(store, { sessionPreviewsResponse: sessionPreviewsUpdated });
    },
    addSessionPreview(sessionPreview: SessionPreview) {
      const updatedSessionPreview = {
        ...sessionPreview,
        machineStartDateTime: Date.parse(sessionPreview.startDate),
      };
      const sessionDay = new Date(sessionPreview.startDate).toDateString();

      const isDayPresent = store
        .sessionPreviewsResponse()
        .some((response) => response.day === sessionDay);

      const sessionPreviewsResponse = !isDayPresent
        ? [
            ...store.sessionPreviewsResponse(),
            { day: sessionDay, sessions: [updatedSessionPreview] },
          ]
        : store.sessionPreviewsResponse().map((response) => {
            const responseDay = new Date(response.day).toDateString();

            if (responseDay !== sessionDay) return response;

            return {
              ...response,
              sessions: [...response.sessions, updatedSessionPreview],
            };
          });

      patchState(store, { sessionPreviewsResponse });
    },
    updateSession(sessionPreview: SessionPreview) {
      const updatedSessionPreview = {
        ...sessionPreview,
        machineStartDateTime: Date.parse(sessionPreview.startDate),
      };
      const sessionDay = new Date(sessionPreview.startDate).toDateString();

      const sessionPreviewsResponse = store
        .sessionPreviewsResponse()
        .map((response) => {
          if (response.day !== sessionDay) return response;

          return {
            ...response,
            sessions: response.sessions.map((session) =>
              session.id === sessionPreview.id
                ? updatedSessionPreview
                : session,
            ),
          };
        });

      patchState(store, { sessionPreviewsResponse });
    },
    removeSession(sessionId: string) {
      const sessionPreviewsResponse = store
        .sessionPreviewsResponse()
        .map((response) => {
          return {
            ...response,
            sessions: response.sessions.filter(
              (session) => session.id !== sessionId,
            ),
          };
        })
        .filter((response) => response.sessions.length > 0);

      patchState(store, { sessionPreviewsResponse });
    },
    setSession(session: Session) {
      patchState(store, { session });
    },
    decreaseParticipantsCount(sessionId: string) {
      const sessionPreviewsResponse = store
        .sessionPreviewsResponse()
        .map((response) => {
          return {
            ...response,
            sessions: response.sessions.map((session) => {
              if (session.id !== sessionId) return session;
              return {
                ...session,
                participantCount: session.participantCount - 1,
              };
            }),
          };
        });
      patchState(store, { sessionPreviewsResponse });
    },
    increaseParticipantsCount(sessionId: string) {
      const sessionPreviewsResponse = store
        .sessionPreviewsResponse()
        .map((response) => {
          return {
            ...response,
            sessions: response.sessions.map((session) => {
              if (session.id !== sessionId) return session;
              return {
                ...session,
                participantCount: session.participantCount + 1,
              };
            }),
          };
        });
      patchState(store, { sessionPreviewsResponse });
    },
    setMessageCollection(messageCollection: MessageCollection | null) {
      if (messageCollection === null) {
        return patchState(store, { messageCollection: null });
      }

      const updatedMessageCollection = {
        ...messageCollection,
        messages: messageCollection.messages.map((message) => {
          return {
            ...message,
            isRead: true,
          };
        }),
      };
      patchState(store, { messageCollection: updatedMessageCollection });
    },
    addMessageToCollection(message: Message) {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return;

      message.isRead =
        message.username.toLowerCase() ===
        store.userStore.username()?.toLowerCase();

      const sessionUser: SessionUser = {
        username: message.username,
        profilePicture: message.pictureUrl,
      };

      const updatedMessageCollection = {
        ...messageCollection,
        users: messageCollection.users.some(
          (user) => user.username === message.username,
        )
          ? messageCollection.users
          : [...messageCollection.users, sessionUser],
        messages: [...messageCollection.messages, message],
      };
      patchState(store, { messageCollection: updatedMessageCollection });
    },
    markMessageAsRead(messageTimestamp: string) {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return;

      const updatedMessageCollection = {
        ...messageCollection,
        messages: messageCollection.messages.map((message) => {
          if (message.timestamp === messageTimestamp) {
            return { ...message, isRead: true };
          }
          return message;
        }),
      };
      patchState(store, { messageCollection: updatedMessageCollection });
    },
    addSessionFileResource(sessionFileResource: SessionFileResource) {
      const session = store.session();
      if (!session) return;

      const fileResources = session.fileResources ?? [];
      const updatedFileResources = [...fileResources, sessionFileResource];
      const updatedSession = {
        ...session,
        fileResources: updatedFileResources,
      };
      patchState(store, { session: updatedSession });
    },
    removeSessionFileResource(sessionFileResource: SessionFileResource) {
      const session = store.session();
      if (!session) return;

      const fileResources = session.fileResources ?? [];
      const updatedFileResources = fileResources.filter(
        (file) => file.id !== sessionFileResource.id,
      );
      const updatedSession = {
        ...session,
        fileResources: updatedFileResources,
      };
      patchState(store, { session: updatedSession });
    },
    addSessionUsers(users: SessionUser[]) {
      const messageCollection = store.messageCollection();
      if (!messageCollection) return;

      const updatedMessageCollection = {
        ...messageCollection,
        users: [...messageCollection.users, ...users],
      };
      patchState(store, { messageCollection: updatedMessageCollection });
    },
    updatePoll(poll: Poll) {
      const session = store.session();
      if (!session) return;

      const polls = session.polls ?? [];

      const updatedPolls = polls.map((p) => {
        if (p.id === poll.id) {
          return poll;
        }
        return p;
      });

      const updatedSession = {
        ...session,
        polls: updatedPolls,
      };
      patchState(store, { session: updatedSession });
    },
    addPoll(poll: Poll) {
      const session = store.session();
      if (!session) return;

      const polls = session.polls ?? [];

      const updatedSession = {
        ...session,
        polls: [...polls, poll],
      };
      patchState(store, { session: updatedSession });
    },
  })),
);
