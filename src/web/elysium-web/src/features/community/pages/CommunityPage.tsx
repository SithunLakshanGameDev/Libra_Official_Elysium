import { useState } from 'react';

import { Check, HeartHandshake, Share2 } from 'lucide-react';
import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
  Typography,
} from '@mui/material';
import { useSnackbar } from 'notistack';

import { StatusChip } from '../../../components/page/Badges';
import { PillTabs } from '../../../components/page/Controls';
import {
  PageCard,
  RailTitle,
} from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageLayout } from '../../../components/layout/PageLayout';
import { useQueryState } from '../../../hooks/useQueryState';
import { roseButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { NewsCover } from '../../news/components/NewsCover';
import {
  events,
  guides,
  opportunities,
  stories,
} from '../data/community';

const tabs = ['stories', 'volunteer', 'events', 'guides'] as const;
type Tab = (typeof tabs)[number];

const tabLabels: Record<Tab, string> = {
  stories: 'Stories',
  volunteer: 'Volunteer',
  events: 'Events',
  guides: 'Guides',
};

export function CommunityPage() {
  const [tab, setTab] = useQueryState<Tab>('tab', 'stories', tabs);
  const [shareOpen, setShareOpen] = useState(false);

  return (
    <PageLayout
      rail={
        <>
          <PageCard>
            <RailTitle id="guidelines-title">Community guidelines</RailTitle>

            <Box
              component="ul"
              aria-labelledby="guidelines-title"
              sx={{
                m: 0,
                mt: 1.25,
                pl: 2.25,
                color: themeTokens.color.ink[700],
                fontSize: '0.84rem',
                lineHeight: 1.7,
              }}
            >
              <li>Be kind and respectful.</li>
              <li>Share only what you know to be true.</li>
              <li>Never include telephone numbers, addresses or identity numbers.</li>
              <li>Everything here is reviewed by the Elysium team before it is published.</li>
            </Box>
          </PageCard>

          <PageCard>
            <RailTitle id="share-title">Want to help?</RailTitle>

            <Typography
              sx={{
                mt: 0.75,
                color: themeTokens.color.ink[600],
                fontSize: '0.84rem',
                lineHeight: 1.5,
              }}
            >
              Even a few hours can make a difference. See tasks that
              need people right now.
            </Typography>

            <Button
              type="button"
              variant="contained"
              startIcon={<HeartHandshake size={18} strokeWidth={1.75} />}
              onClick={() => setTab('volunteer')}
              sx={{ ...roseButtonSx, mt: 2 }}
            >
              See volunteer tasks
            </Button>
          </PageCard>
        </>
      }
    >
      <PageCard labelledBy="community-title">
        <PageHeader
          id="community-title"
          title="Community"
          subtitle="Stories, support and a stronger tomorrow, together."
          actions={
            <Button
              type="button"
              variant="contained"
              startIcon={<Share2 size={18} strokeWidth={1.75} />}
              onClick={() => setShareOpen(true)}
              sx={roseButtonSx}
            >
              Share a story
            </Button>
          }
        />

        <Box sx={{ mt: 2.5 }}>
          <PillTabs
            value={tab}
            onChange={setTab}
            ariaLabel="Community sections"
            idPrefix="community"
            options={tabs.map((value) => ({
              value,
              label: tabLabels[value],
            }))}
          />
        </Box>

        <Box
          role="tabpanel"
          id="community-panel"
          aria-labelledby={`community-tab-${tab}`}
          sx={{ mt: 2.5 }}
        >
          {tab === 'stories' && <StoriesPanel />}
          {tab === 'volunteer' && <VolunteerPanel />}
          {tab === 'events' && <EventsPanel />}
          {tab === 'guides' && <GuidesPanel />}
        </Box>
      </PageCard>

      <ShareStoryDialog
        open={shareOpen}
        onClose={() => setShareOpen(false)}
      />
    </PageLayout>
  );
}

function StoriesPanel() {
  return (
    <Box
      component="ul"
      sx={{
        display: 'grid',
        gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 260px), 1fr))',
        gap: 2,
        m: 0,
        p: 0,
        listStyle: 'none',
      }}
    >
      {stories.map((story) => (
          <Box
            component="li"
            key={story.id}
            sx={{
              display: 'flex',
              flexDirection: 'column',
              overflow: 'hidden',
              borderRadius: '18px',
              backgroundColor: 'var(--panel-bg)',
              border: `1px solid ${themeTokens.color.line.subtle}`,
            }}
          >
            <NewsCover scene={story.scene} height={130} />

            <Box sx={{ display: 'flex', flexDirection: 'column', flexGrow: 1, gap: 1, p: 2 }}>
              <Typography
                component="h3"
                sx={{
                  color: themeTokens.color.ink[950],
                  fontSize: '1rem',
                  fontWeight: 750,
                  lineHeight: 1.3,
                }}
              >
                {story.title}
              </Typography>

              <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.82rem', lineHeight: 1.5 }}>
                {story.excerpt}
              </Typography>

              <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.74rem' }}>
                {story.author} &middot; {story.postedLabel}
              </Typography>
            </Box>
          </Box>
      ))}
    </Box>
  );
}

function VolunteerPanel() {
  const { enqueueSnackbar } = useSnackbar();
  const [joined, setJoined] = useState<Set<string>>(new Set());

  const toggle = (id: string, title: string) =>
    setJoined((current) => {
      const next = new Set(current);

      if (next.has(id)) {
        next.delete(id);
        enqueueSnackbar(`You have withdrawn from “${title}”.`, { variant: 'info' });
      } else {
        next.add(id);
        enqueueSnackbar(`Thank you! You are signed up for “${title}”.`, { variant: 'success' });
      }

      return next;
    });

  return (
    <Box sx={{ display: 'grid', gap: 1.5 }}>
      <Box
        component="img"
        src="/assets/images/volunteers/volunteer-team.jpg"
        alt="Illustrative photograph: volunteers working together to support their community"
        loading="lazy"
        decoding="async"
        onError={(event) => {
          const target = event.currentTarget as HTMLImageElement;
          target.src = '/assets/images/fallback.jpg';
        }}
        sx={{
          display: 'block',
          width: '100%',
          height: 160,
          objectFit: 'cover',
          borderRadius: '16px',
          border: `1px solid ${themeTokens.color.line.subtle}`,
        }}
      />
      <Box component="ul" sx={{ display: 'grid', gap: 1.25, m: 0, p: 0, listStyle: 'none' }}>
      {opportunities.map((item) => {
        const isJoined = joined.has(item.id);
        const filled = item.filled + (isJoined ? 1 : 0);
        const spotsLeft = item.needed - filled;
        const full = spotsLeft <= 0 && !isJoined;

        return (
          <Box
            component="li"
            key={item.id}
            sx={{
              display: 'grid',
              gridTemplateColumns: { xs: '1fr', md: 'minmax(0, 1fr) 180px auto' },
              alignItems: 'center',
              gap: 1.5,
              p: 1.75,
              borderRadius: '16px',
              backgroundColor: 'var(--panel-bg)',
              border: `1px solid ${themeTokens.color.line.subtle}`,
            }}
          >
            <Box sx={{ minWidth: 0 }}>
              <Typography
                component="h3"
                sx={{ color: themeTokens.color.ink[950], fontSize: '0.95rem', fontWeight: 750 }}
              >
                {item.title}
              </Typography>
              <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.78rem' }}>
                {item.district} &middot; {item.when} &middot; {item.skills}
              </Typography>
              <Typography sx={{ mt: 0.5, color: themeTokens.color.ink[700], fontSize: '0.82rem', lineHeight: 1.5 }}>
                {item.description}
              </Typography>
            </Box>

            <Box>
              <StatusChip
                tone={full ? 'red' : spotsLeft <= 2 ? 'gold' : 'mint'}
                label={full ? 'Full' : `${spotsLeft} spot${spotsLeft === 1 ? '' : 's'} left`}
              />
              <Typography sx={{ mt: 0.5, color: themeTokens.color.ink[600], fontSize: '0.74rem' }}>
                {filled} of {item.needed} volunteers
              </Typography>
            </Box>

            <Button
              type="button"
              variant={isJoined ? 'outlined' : 'contained'}
              disabled={full}
              onClick={() => toggle(item.id, item.title)}
              startIcon={isJoined ? <Check size={18} strokeWidth={1.75} /> : undefined}
              aria-label={`${isJoined ? 'Withdraw from' : 'Sign up for'} ${item.title}`}
              sx={isJoined ? { minHeight: 40 } : { ...roseButtonSx, minHeight: 40, px: 2.5 }}
            >
              {isJoined ? 'Signed up' : 'Sign up'}
            </Button>
          </Box>
        );
      })}
    </Box>
    </Box>
  );
}

function EventsPanel() {
  return (
    <Box component="ul" sx={{ display: 'grid', gap: 1.25, m: 0, p: 0, listStyle: 'none' }}>
      {events.map((event) => (
        <Box
          component="li"
          key={event.id}
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 2,
            p: 1.75,
            borderRadius: '16px',
            backgroundColor: 'var(--panel-bg)',
            border: `1px solid ${themeTokens.color.line.subtle}`,
          }}
        >
          <Box
            aria-hidden="true"
            sx={{
              display: 'grid',
              flexShrink: 0,
              placeItems: 'center',
              width: 56,
              height: 60,
              borderRadius: '14px',
              color: themeTokens.color.brand.lavender,
              backgroundColor: themeTokens.color.brand.lavenderSoft,
              lineHeight: 1.1,
              textAlign: 'center',
            }}
          >
            <Box>
              <Box sx={{ fontSize: '0.68rem', fontWeight: 700, textTransform: 'uppercase' }}>
                {event.month}
              </Box>
              <Box sx={{ fontSize: '1.4rem', fontWeight: 750 }}>{event.day}</Box>
            </Box>
          </Box>

          <Box>
            <Typography
              component="h3"
              sx={{ color: themeTokens.color.ink[950], fontSize: '0.95rem', fontWeight: 750 }}
            >
              {event.title}
            </Typography>
            <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem' }}>
              {event.place} &middot; {event.time}
            </Typography>
          </Box>
        </Box>
      ))}
    </Box>
  );
}

function GuidesPanel() {
  return (
    <Box component="ul" sx={{ display: 'grid', gap: 1.25, m: 0, p: 0, listStyle: 'none' }}>
      {guides.map((item) => (
        <Box
          component="li"
          key={item.id}
          sx={{
            display: 'grid',
            gap: 0.5,
            p: 1.75,
            borderRadius: '16px',
            backgroundColor: 'var(--panel-bg)',
            border: `1px solid ${themeTokens.color.line.subtle}`,
          }}
        >
          <Box>
            <StatusChip tone="lavender" label={item.topic} />
          </Box>

          <Typography
            component="h3"
            sx={{ color: themeTokens.color.ink[950], fontSize: '0.95rem', fontWeight: 750 }}
          >
            {item.title}
          </Typography>

          <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.84rem', lineHeight: 1.5 }}>
            {item.summary}
          </Typography>

          <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.76rem' }}>
            Reviewed by the Elysium team &middot; updated {item.updatedLabel}
          </Typography>
        </Box>
      ))}
    </Box>
  );
}

function ShareStoryDialog({
  open,
  onClose,
}: {
  open: boolean;
  onClose: () => void;
}) {
  const { enqueueSnackbar } = useSnackbar();
  const [title, setTitle] = useState('');
  const [story, setStory] = useState('');
  const [errors, setErrors] = useState<{ title?: string; story?: string }>({});

  const close = () => {
    setErrors({});
    onClose();
  };

  const submit = () => {
    const found: typeof errors = {};

    if (title.trim().length < 3) found.title = 'Please add a short title.';
    if (story.trim().length < 30) found.story = 'Please write at least 30 characters.';

    if (found.title || found.story) {
      setErrors(found);
      return;
    }

    // Stand-in for POST to the community service; stories are moderated before publishing.
    enqueueSnackbar('Thank you! Your story will appear once it has been reviewed.', {
      variant: 'success',
    });
    setTitle('');
    setStory('');
    close();
  };

  return (
    <Dialog open={open} onClose={close} fullWidth maxWidth="sm" aria-labelledby="share-story-title">
      <DialogTitle id="share-story-title">Share a story</DialogTitle>

      <DialogContent sx={{ display: 'grid', gap: 2, pt: 1 }}>
        <Box
          component="ul"
          aria-label="Before you submit"
          sx={{
            m: 0,
            pl: 2.25,
            color: themeTokens.color.ink[700],
            fontSize: '0.86rem',
            lineHeight: 1.6,
          }}
        >
          <li>Submissions are reviewed by the Elysium team.</li>
          <li>Your story will not appear straight away.</li>
          <li>It may be corrected, shortened or declined.</li>
          <li>
            Do not include personal telephone numbers, home addresses or
            identity numbers.
          </li>
        </Box>

        <TextField
          label="Title"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          error={Boolean(errors.title)}
          helperText={errors.title}
          slotProps={{ htmlInput: { maxLength: 80 } }}
          sx={{ mt: 1 }}
        />

        <TextField
          label="Your story"
          value={story}
          onChange={(event) => setStory(event.target.value)}
          multiline
          minRows={5}
          error={Boolean(errors.story)}
          helperText={errors.story ?? `${story.length} / 1200`}
          slotProps={{ htmlInput: { maxLength: 1200 } }}
        />
      </DialogContent>

      <DialogActions sx={{ px: 3, pb: 2 }}>
        <Button onClick={close}>Cancel</Button>
        <Button type="button" variant="contained" onClick={submit} sx={roseButtonSx}>
          Submit for review
        </Button>
      </DialogActions>
    </Dialog>
  );
}
